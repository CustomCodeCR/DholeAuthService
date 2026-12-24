using Dhole.Auth.Application.Abstractions.Authentication;
using Dhole.Auth.Application.Abstractions.Permissions;
using Dhole.Auth.Domain.Roles.Entities;
using Dhole.Auth.Domain.Scopes.Entities;
using Dhole.Auth.Domain.Shared;
using Dhole.Auth.Domain.Users.Entities;
using Dhole.Auth.Domain.Users.Enums;
using Dhole.Auth.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Dhole.Auth.Persistence.Seed;

public sealed class DatabaseSeeder(
    ServiceDbContext dbContext,
    IPasswordHasher passwordHasher,
    IEffectivePermissionCache permissionCache,
    IOptions<SuperAdminSeedOptions> superAdminOptions
)
{
    private const string PricingWorkspaceScope = "pricing.workspace.access";
    private const string CompetitorAnalysisScope = "pricing.competitor-analysis.manage";
    // Storage API uses its own file permissions. Grant only upload and content download
    // to Pricing; the analysis-specific scope still gates the UI and Pricing endpoints.
    private const string StorageFilesCreateScope = "storage.files.create";
    private const string StorageFilesDownloadScope = "storage.files.download";
    private static readonly string[] PricingAverageScopes =
    [
        "pricing.market-benchmark.view",
        "pricing.market-benchmark.calculate",
        "pricing.auto-pricing.view",
        "pricing.auto-pricing.calculate",
    ];
    private const string RateRequestCreateScope = "pricing.rate-request.create";
    private const string RateRequestViewSelectedScope = "pricing.rate-request.view-selected";
    private const string RateRequestViewAllScope = "pricing.rate-request.view-all";

    private readonly SuperAdminSeedOptions _superAdmin = superAdminOptions.Value;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedScopesAsync(cancellationToken);
        await SeedCourierRolesAsync(cancellationToken);
        await RetireUnrequestedAutoCreatedRolesAsync(cancellationToken);
        await EnsureAdministratorCredentialScopesAsync(cancellationToken);
        await AssignAllScopesToSuperUserAsync(cancellationToken);
        await EnsurePricingWorkspaceScopeAsync(cancellationToken);
        await SeedSuperAdminAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        if (
            !await dbContext.Roles.AnyAsync(
                x => x.Name == AuthConstants.SystemRoles.Administrator,
                cancellationToken
            )
        )
        {
            var administrator = Role.Create(
                AuthConstants.SystemRoles.Administrator,
                "Rol administrador del sistema.",
                isSystemRole: true,
                createdBy: null
            );

            await dbContext.Roles.AddAsync(administrator, cancellationToken);
        }

        if (
            !await dbContext.Roles.AnyAsync(
                x => x.Name == AuthConstants.SystemRoles.SuperUser,
                cancellationToken
            )
        )
        {
            var superUser = Role.Create(
                AuthConstants.SystemRoles.SuperUser,
                "Rol superusuario con todos los permisos activos.",
                isSystemRole: true,
                createdBy: null
            );

            await dbContext.Roles.AddAsync(superUser, cancellationToken);
        }

        if (
            !await dbContext.Roles.AnyAsync(
                x => x.Name == AuthConstants.SystemRoles.Pricing,
                cancellationToken
            )
        )
        {
            var pricing = Role.Create(
                AuthConstants.SystemRoles.Pricing,
                "Rol operativo base de Pricing. Las vistas y acciones adicionales se habilitan por scope.",
                isSystemRole: true,
                createdBy: null
            );

            await dbContext.Roles.AddAsync(pricing, cancellationToken);
        }

        foreach (var name in OperationsRolePolicy.BusinessRoles)
        {
            if (!await dbContext.Roles.IgnoreQueryFilters().AnyAsync(r => r.Name == name, cancellationToken))
                await dbContext.Roles.AddAsync(Role.Create(name, "Rol de negocio de Operaciones.", isSystemRole: false), cancellationToken);
        }
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Do not overwrite manually customized roles or resurrect deleted ones.
    private async Task SeedCourierRolesAsync(CancellationToken cancellationToken)
    {
        foreach (var (name, codes) in CourierRolePolicy.Grants)
        {
            if (await dbContext.Roles.IgnoreQueryFilters().AnyAsync(r => r.Name == name, cancellationToken))
                continue;
            var ids = await dbContext.Scopes.Where(s => s.IsActive && codes.Contains(s.Code))
                .Select(s => s.Id).ToListAsync(cancellationToken);
            if (ids.Count != codes.Length)
                throw new InvalidOperationException("Faltan scopes requeridos para el rol Courier.");
            var role = Role.Create(name, "Rol de negocio exclusivo de Courier.", isSystemRole: false);
            foreach (var id in ids) role.AssignScope(id, assignedBy: null);
            await dbContext.Roles.AddAsync(role, cancellationToken);
        }
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedScopesAsync(CancellationToken cancellationToken)
    {
        var definitions = AuthScopeCatalog.Scopes
            .GroupBy(x => x.Code.Trim().ToLowerInvariant(), StringComparer.OrdinalIgnoreCase)
            .Select(x => x.First())
            .ToDictionary(
                x => x.Code.Trim().ToLowerInvariant(),
                StringComparer.OrdinalIgnoreCase
            );

        var affectedUserIds = new HashSet<Guid>();
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            // Each retry must reload persisted state and discard rolled-back tracked entities/outbox rows.
            // SeedRolesAsync has already saved its changes before this method runs.
            dbContext.ChangeTracker.Clear();
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
            var attemptUserIds = new HashSet<Guid>();
            await MigrateSignatureGrantsAsync(attemptUserIds, cancellationToken);
            var existingScopes = await dbContext.Scopes.ToListAsync(cancellationToken);

            foreach (var scope in existingScopes)
            {
                if (!definitions.TryGetValue(scope.Code, out var definition))
                {
                    continue;
                }

                scope.UpdateDefinition(definition.Name, definition.Description);
            }

            var existingCodes = existingScopes
                .Select(x => x.Code)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var definition in definitions.Values)
            {
                if (existingCodes.Contains(definition.Code))
                {
                    continue;
                }

                await dbContext.Scopes.AddAsync(
                    Scope.Create(definition.Code, definition.Name, definition.Description),
                    cancellationToken
                );
            }

            // Persist new catalog rows first, then migrate grants in the same transaction.
            // Old grants are retired below only after the replacement grants are staged.
            await dbContext.SaveChangesAsync(cancellationToken);
            await MigrateGranularGrantsAsync(CourierScopes.RetiredGrants, null, attemptUserIds, cancellationToken);
            // Only copy retained legacy grants when a target scope is introduced.
            // A later seed must never restore an explicitly revoked permission.
            var introduced = definitions.Keys.Where(code => !existingCodes.Contains(code)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            await MigrateGranularGrantsAsync(GranularScopeGrantMigration.ExistingGrants, introduced, attemptUserIds, cancellationToken);
            await BackfillAdministratorWebhookGrantsAsync(introduced, attemptUserIds, cancellationToken);
            if (introduced.Contains(OperationsRolePolicy.GlobalCaseEditScope))
                await BackfillGlobalOperationsRolesAsync(attemptUserIds, cancellationToken);
            foreach (var code in new[] { OperationsRolePolicy.CancelCaseScope, AuthConstants.Scopes.ManageOperationsUrgency }.Where(introduced.Contains))
            {
                var scopeId = await dbContext.Scopes.Where(s => s.Code == code)
                    .Select(s => s.Id).SingleAsync(cancellationToken);
                var cancelRoleIds = await dbContext.Roles.Where(r => r.IsActive && !r.IsDeleted && OperationsRolePolicy.CancelCaseRoles.Contains(r.Name))
                    .Select(r => r.Id).ToArrayAsync(cancellationToken);
                var granted = await dbContext.RoleScopes.Where(g => g.ScopeId == scopeId)
                    .Select(g => g.RoleId).ToArrayAsync(cancellationToken);
                foreach (var roleId in cancelRoleIds.Except(granted))
                    dbContext.RoleScopes.Add(RoleScope.Create(roleId, scopeId, assignedBy: null));
                attemptUserIds.UnionWith(await dbContext.UserRoles.Where(g => cancelRoleIds.Contains(g.RoleId))
                    .Select(g => g.UserId).Distinct().ToListAsync(cancellationToken));
            }
            // Independent grants: backfill only on introduction so later revocations are preserved.
            foreach (var customerScope in new[] { OperationsRolePolicy.ChangeDivisionScope, OperationsRolePolicy.ChangeAccountScope }.Where(introduced.Contains))
            {
                var scopeId = await dbContext.Scopes.Where(s => s.Code == customerScope)
                    .Select(s => s.Id).SingleAsync(cancellationToken);
                var roleIds = await dbContext.Roles
                    .Where(r => r.IsActive && !r.IsDeleted && OperationsRolePolicy.CustomerChangeRoles.Contains(r.Name))
                    .Select(r => r.Id).ToArrayAsync(cancellationToken);
                var granted = await dbContext.RoleScopes.Where(g => g.ScopeId == scopeId)
                    .Select(g => g.RoleId).ToArrayAsync(cancellationToken);
                foreach (var roleId in roleIds.Except(granted))
                    dbContext.RoleScopes.Add(RoleScope.Create(roleId, scopeId, assignedBy: null));
                attemptUserIds.UnionWith(await dbContext.UserRoles.Where(g => roleIds.Contains(g.RoleId))
                    .Select(g => g.UserId).Distinct().ToListAsync(cancellationToken));
            }
            await BackfillCrmCalendarRoleGrantsAsync(introduced, attemptUserIds, cancellationToken);
            await BackfillPricingDashboardRoleGrantsAsync(introduced, attemptUserIds, cancellationToken);
            await BackfillConfigEndpointTeamGrantsAsync(introduced, attemptUserIds, cancellationToken);
            // Backfill only newly introduced authenticated baseline scopes. Never restore a revoked grant.
            var baselineIntroduced = NotificationInboxInitialGrants.Codes.Where(introduced.Contains).ToArray();
            if (baselineIntroduced.Length > 0)
            {
                var targets = await dbContext.Scopes.AsNoTracking()
                    .Where(x => x.IsActive && baselineIntroduced.Contains(x.Code)).Select(x => x.Id).ToListAsync(cancellationToken);
                foreach (var target in targets)
                {
                    var users = await dbContext.Users.AsNoTracking()
                        .Where(x => !x.IsDeleted && !dbContext.UserScopes.Any(g => g.UserId == x.Id && g.ScopeId == target))
                        .Select(x => x.Id).ToListAsync(cancellationToken);
                    foreach (var id in users)
                    {
                        dbContext.UserScopes.Add(UserScope.Create(id, target));
                        attemptUserIds.Add(id);
                    }
                }
            }


            var obsoleteScopeIds = existingScopes
                .Where(x => !definitions.ContainsKey(x.Code))
                .Select(x => x.Id)
                .ToArray();

            if (obsoleteScopeIds.Length > 0)
            {
                var directUsers = await dbContext.UserScopes
                    .Where(x => obsoleteScopeIds.Contains(x.ScopeId))
                    .Select(x => x.UserId)
                    .Distinct()
                    .ToListAsync(cancellationToken);
                attemptUserIds.UnionWith(directUsers);

                var affectedRoleIds = await dbContext.RoleScopes
                    .Where(x => obsoleteScopeIds.Contains(x.ScopeId))
                    .Select(x => x.RoleId)
                    .Distinct()
                    .ToListAsync(cancellationToken);

                if (affectedRoleIds.Count > 0)
                {
                    var roleUsers = await dbContext.UserRoles
                        .Where(x => affectedRoleIds.Contains(x.RoleId))
                        .Select(x => x.UserId)
                        .Distinct()
                        .ToListAsync(cancellationToken);
                    attemptUserIds.UnionWith(roleUsers);
                }

                await dbContext.UserScopes
                    .Where(x => obsoleteScopeIds.Contains(x.ScopeId))
                    .ExecuteDeleteAsync(cancellationToken);
                await dbContext.RoleScopes
                    .Where(x => obsoleteScopeIds.Contains(x.ScopeId))
                    .ExecuteDeleteAsync(cancellationToken);
                await dbContext.Scopes
                    .Where(x => obsoleteScopeIds.Contains(x.Id))
                    .ExecuteDeleteAsync(cancellationToken);
            }

            foreach (var userId in attemptUserIds)
                dbContext.QueuePermissionRefresh(userId);
            await dbContext.SaveChangesAsync(cancellationToken);
            affectedUserIds.UnionWith(attemptUserIds);
            await transaction.CommitAsync(cancellationToken);
        });

        foreach (var userId in affectedUserIds)
        {
            await permissionCache.RemoveAsync(userId, cancellationToken);
        }
    }

    // The new marker is introduced once, atomically with grants and permission
    // refresh events. Preserve existing role IDs and manually assigned permissions.
    private async Task BackfillGlobalOperationsRolesAsync(HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        var names = OperationsRolePolicy.GlobalCaseRoles;
        var roleIds = await dbContext.Roles.AsNoTracking()
            .Where(r => r.IsActive && !r.IsDeleted && names.Contains(r.Name))
            .Select(r => r.Id).ToArrayAsync(ct);
        var codes = OperationsRolePolicy.GlobalCaseScopes();
        var targets = await dbContext.Scopes.AsNoTracking().Where(s => s.IsActive && codes.Contains(s.Code))
            .Select(s => s.Id).ToArrayAsync(ct);
        var existing = (await dbContext.RoleScopes.Where(g => roleIds.Contains(g.RoleId) && targets.Contains(g.ScopeId))
            .ToListAsync(ct)).Select(g => (g.RoleId, g.ScopeId)).ToHashSet();
        foreach (var roleId in roleIds)
            foreach (var scopeId in targets)
                if (existing.Add((roleId, scopeId)))
                    dbContext.RoleScopes.Add(RoleScope.Create(roleId, scopeId, assignedBy: null));
        affectedUsers.UnionWith(await dbContext.UserRoles.Where(g => roleIds.Contains(g.RoleId))
            .Select(g => g.UserId).Distinct().ToListAsync(ct));
    }

    // The administrator historically receives both legacy webhook grants after scope seeding.
    // A fresh database has no legacy assignments to copy. Seed equivalent new defaults only
    // at first introduction; never restore a granular grant explicitly revoked later.
    private async Task BackfillAdministratorWebhookGrantsAsync(HashSet<string> introduced, HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        var codes = GranularScopeGrantMigration.ExistingGrants[WebhookScopes.Read]
            .Concat(GranularScopeGrantMigration.ExistingGrants[WebhookScopes.Manage])
            .Where(introduced.Contains).ToArray();
        if (codes.Length == 0) return;
        var admin = await dbContext.Roles.SingleOrDefaultAsync(r => r.Name == AuthConstants.SystemRoles.Administrator, ct);
        if (admin is null) return;
        var granted = await dbContext.RoleScopes.Where(g => g.RoleId == admin.Id)
            .Select(g => g.ScopeId).ToListAsync(ct);
        var targets = await dbContext.Scopes.Where(s => s.IsActive && codes.Contains(s.Code))
            .Select(s => s.Id).ToListAsync(ct);
        var existing = granted.ToHashSet();
        foreach (var target in targets)
            if (existing.Add(target)) dbContext.RoleScopes.Add(RoleScope.Create(admin.Id, target, assignedBy: null));
        affectedUsers.UnionWith(await dbContext.UserRoles.Where(g => g.RoleId == admin.Id)
            .Select(g => g.UserId).Distinct().ToListAsync(ct));
    }

    // Preserve the existing CRM calendar role-only read path at introduction.
    // No calendar mutation permissions are derived from a role name.
    private async Task BackfillCrmCalendarRoleGrantsAsync(HashSet<string> introduced, HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        string[] calendarCodes = ["dhole.crm.activities.view", "dhole.crm.activities.view-bitacora", "dhole.crm.activities.view-detail", "dhole.crm.activities.view-notes", "dhole.crm.activities.view-commitments", "dhole.crm.activities.view-participants", "dhole.crm.activities.view-report", "dhole.crm.calendar.view-labels", "dhole.crm.calendar.view-users", "dhole.crm.followup-policies.view", "dhole.crm.followups.view", "dhole.crm.followups.view-detail", "dhole.crm.followups.view-origin", "dhole.crm.followups.view-invitees", "dhole.crm.followups.view-history", "dhole.crm.followups.view-parent-activity"];
        var codes = calendarCodes.Where(introduced.Contains).ToArray();
        if (codes.Length == 0) return;
        var roleNames = new HashSet<string>(["Administrador","Administrator","Admin","SuperUsuario","SuperUser","SuperAdmin","SuperAdministrador"], StringComparer.OrdinalIgnoreCase);
        var roles = (await dbContext.Roles.AsNoTracking().ToListAsync(ct)).Where(r => roleNames.Contains(r.Name)).Select(r => r.Id).ToArray();
        var targets = await dbContext.Scopes.Where(s => s.IsActive && codes.Contains(s.Code)).Select(s => s.Id).ToListAsync(ct);
        var existing = (await dbContext.RoleScopes.Where(g => roles.Contains(g.RoleId) && targets.Contains(g.ScopeId)).ToListAsync(ct))
            .Select(g => (g.RoleId, g.ScopeId)).ToHashSet();
        foreach (var role in roles)
            foreach (var target in targets)
                if (existing.Add((role, target))) dbContext.RoleScopes.Add(RoleScope.Create(role, target, assignedBy: null));
        affectedUsers.UnionWith(await dbContext.UserRoles.Where(g => roles.Contains(g.RoleId)).Select(g => g.UserId).Distinct().ToListAsync(ct));
    }

    // The dashboards historically also accepted the exact SuperUsuario/SuperUser role aliases.
    // Preserve those role grants only on first introduction; never regrant revoked permissions.
    private async Task BackfillPricingDashboardRoleGrantsAsync(HashSet<string> introduced, HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        string[] dashboardCodes = ["dhole.pricing.seller-rates.view-dashboard", "dhole.pricing.rate-requests.view-dashboard"];
        var codes = dashboardCodes.Where(introduced.Contains).ToArray();
        if (codes.Length == 0) return;
        var roleNames = new HashSet<string>(["SuperUsuario", "SuperUser"], StringComparer.OrdinalIgnoreCase);
        var roles = (await dbContext.Roles.AsNoTracking().ToListAsync(ct)).Where(r => roleNames.Contains(r.Name)).Select(r => r.Id).ToArray();
        var targets = await dbContext.Scopes.Where(s => s.IsActive && codes.Contains(s.Code)).Select(s => s.Id).ToListAsync(ct);
        var existing = (await dbContext.RoleScopes.Where(g => roles.Contains(g.RoleId) && targets.Contains(g.ScopeId)).ToListAsync(ct))
            .Select(g => (g.RoleId, g.ScopeId)).ToHashSet();
        existing.UnionWith(dbContext.RoleScopes.Local.Select(g => (g.RoleId, g.ScopeId)));
        foreach (var role in roles)
            foreach (var target in targets)
                if (existing.Add((role, target))) dbContext.RoleScopes.Add(RoleScope.Create(role, target, assignedBy: null));
        affectedUsers.UnionWith(await dbContext.UserRoles.Where(g => roles.Contains(g.RoleId)).Select(g => g.UserId).Distinct().ToListAsync(ct));
    }

    // Preserve existing team-derived grants as team grants, never direct user grants.
    // EnsureCreated test databases omit the SQL-only projection table; migrated DBs have it.
    private async Task BackfillConfigEndpointTeamGrantsAsync(HashSet<string> introduced, HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        var mappings = OperationsTeamScopePolicy.ConfigEndpointGrants.Where(g => introduced.Contains(g.Target)).ToArray();
        if (mappings.Length == 0) return;
        var exists = await dbContext.Database.SqlQueryRaw<bool>(
            """SELECT to_regclass('auth."OperationsTeamScopeGrants"') IS NOT NULL AS "Value" """).SingleAsync(ct);
        if (!exists) return;
        await dbContext.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(839162097425);", ct);
        foreach (var (source, target) in mappings)
        {
            var users = await dbContext.Database.SqlQuery<Guid>($"""
                SELECT "UserId" AS "Value" FROM auth."OperationsTeamScopeGrants" WHERE "ScopeCode" = {source}
                """).ToListAsync(ct);
            foreach (var userId in users)
            {
                await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO auth."OperationsTeamScopeGrants" ("UserId", "ScopeCode")
                    VALUES ({userId}, {target}) ON CONFLICT DO NOTHING
                    """, ct);
                affectedUsers.Add(userId);
            }
        }
    }

    // One-time migration: after the legacy rows are retired, subsequent seed runs
    // do not recreate grants that an administrator has explicitly revoked.
    private async Task MigrateGranularGrantsAsync(
        IReadOnlyDictionary<string, string[]> mapping, HashSet<string>? introduced,
        HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        foreach (var (oldCode, candidates) in mapping)
        {
            var newCodes = candidates.Where(code => introduced is null || introduced.Contains(code)).ToArray();
            if (newCodes.Length == 0) continue;
            var old = await dbContext.Scopes.AsNoTracking().SingleOrDefaultAsync(x => x.Code == oldCode, ct);
            if (old is null || !old.IsActive) continue;

            var users = await dbContext.UserScopes.AsNoTracking().Where(x => x.ScopeId == old.Id).ToListAsync(ct);
            var roles = await dbContext.RoleScopes.AsNoTracking().Where(x => x.ScopeId == old.Id).ToListAsync(ct);
            var roleIds = roles.Select(x => x.RoleId).Distinct().ToArray();
            affectedUsers.UnionWith(users.Select(x => x.UserId));
            affectedUsers.UnionWith(await dbContext.UserRoles.Where(x => roleIds.Contains(x.RoleId))
                .Select(x => x.UserId).Distinct().ToListAsync(ct));

            foreach (var newCode in newCodes)
            {
                var target = await dbContext.Scopes.AsNoTracking().SingleAsync(x => x.Code == newCode, ct);
                if (!target.IsActive) throw new InvalidOperationException("Inactive replacement permission: " + newCode);
                var targetUsers = (await dbContext.UserScopes.Where(x => x.ScopeId == target.Id)
                    .Select(x => x.UserId).ToListAsync(ct)).ToHashSet();
                var targetRoles = (await dbContext.RoleScopes.Where(x => x.ScopeId == target.Id)
                    .Select(x => x.RoleId).ToListAsync(ct)).ToHashSet();
                foreach (var user in users)
                    if (targetUsers.Add(user.UserId))
                        dbContext.UserScopes.Add(UserScope.Create(user.UserId, target.Id, user.AssignedBy));
                foreach (var role in roles)
                    if (targetRoles.Add(role.RoleId))
                        dbContext.RoleScopes.Add(RoleScope.Create(role.RoleId, target.Id, role.AssignedBy));
            }
            // Flush each source within the surrounding transaction so later sources
            // targeting the same scope see prior grants and cannot insert duplicates.
            await dbContext.SaveChangesAsync(ct);
        }
    }

    // Keep the original authorization boundary: only the four equivalent CRUD grants migrate.
    // Renaming in place retains assignment IDs and metadata. A partially migrated DB is reconciled
    // without duplicating assignments. Other cms.* permissions are removed by the catalog reconciler.
    private async Task MigrateSignatureGrantsAsync(HashSet<Guid> affectedUsers, CancellationToken ct)
    {
        foreach (var (oldCode, newCode) in ContentScopes.RetiredSignatureGrants)
        {
            var old = await dbContext.Scopes.AsNoTracking().SingleOrDefaultAsync(x => x.Code == oldCode, ct);
            if (old is null || !old.IsActive) continue;
            affectedUsers.UnionWith(await dbContext.UserScopes.Where(x => x.ScopeId == old.Id)
                .Select(x => x.UserId).Distinct().ToListAsync(ct));
            var oldRoles = dbContext.RoleScopes.Where(x => x.ScopeId == old.Id).Select(x => x.RoleId);
            affectedUsers.UnionWith(await dbContext.UserRoles.Where(x => oldRoles.Contains(x.RoleId))
                .Select(x => x.UserId).Distinct().ToListAsync(ct));

            var target = await dbContext.Scopes.AsNoTracking().SingleOrDefaultAsync(x => x.Code == newCode, ct);
            if (target is null)
            {
                await dbContext.Scopes.Where(x => x.Id == old.Id)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Code, newCode), ct);
                continue;
            }
            if (!target.IsActive) throw new InvalidOperationException("Inactive signature permission: " + newCode);
            var targetUsers = dbContext.UserScopes.Where(x => x.ScopeId == target.Id).Select(x => x.UserId);
            var targetRoles = dbContext.RoleScopes.Where(x => x.ScopeId == target.Id).Select(x => x.RoleId);
            await dbContext.UserScopes.Where(x => x.ScopeId == old.Id && targetUsers.Contains(x.UserId)).ExecuteDeleteAsync(ct);
            await dbContext.RoleScopes.Where(x => x.ScopeId == old.Id && targetRoles.Contains(x.RoleId)).ExecuteDeleteAsync(ct);
            await dbContext.UserScopes.Where(x => x.ScopeId == old.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ScopeId, target.Id), ct);
            await dbContext.RoleScopes.Where(x => x.ScopeId == old.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ScopeId, target.Id), ct);
            await dbContext.Scopes.Where(x => x.Id == old.Id).ExecuteDeleteAsync(ct);
        }
    }

    /// <summary>
    /// Create narrowly scoped Dynamics roles. Role membership is NEVER automatic;
    /// administrators may assign these roles through DholeAuth.
    /// The standard SuperUsuario seed independently receives all active scopes.
    /// </summary>
    /// <summary>
    /// Retire only the exact seven formerly auto-created roles disallowed by the
    /// business owner. Keep all scopes and unrelated roles. User role memberships
    /// are removed so permissions and realtime caches cannot retain obsolete grants.
    /// Soft-deleting Role emits the existing immutable role-deleted audit Outbox event.
    /// </summary>
    private async Task RetireUnrequestedAutoCreatedRolesAsync(CancellationToken cancellationToken)
    {
        var obsoleteNames = OperationsRolePolicy.DeprecatedAutoCreated;
        var roles = await dbContext.Roles
            .Where(role => !role.IsDeleted && obsoleteNames.Contains(role.Name))
            .ToListAsync(cancellationToken);

        if (roles.Count == 0) return;

        var roleIds = roles.Select(role => role.Id).ToArray();
        var assignments = await dbContext.UserRoles
            .Where(assignment => roleIds.Contains(assignment.RoleId))
            .ToListAsync(cancellationToken);
        var affectedUsers = assignments.Select(assignment => assignment.UserId).Distinct().ToArray();

        dbContext.UserRoles.RemoveRange(assignments);
        foreach (var role in roles) role.Delete(deletedBy: null);
        await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var userId in affectedUsers)
            await permissionCache.RemoveAsync(userId, cancellationToken);
    }

    private async Task EnsureAdministratorCredentialScopesAsync(CancellationToken cancellationToken)
    {
        var administratorRole = await dbContext.Roles
            .Include(x => x.Scopes)
            .FirstOrDefaultAsync(
                x => x.Name == AuthConstants.SystemRoles.Administrator,
                cancellationToken
            );

        if (administratorRole is null)
        {
            return;
        }

        var credentialScopeCodes = new[]
        {
            AuthConstants.Scopes.UserChangePassword,
            AuthConstants.Scopes.UserSendCredentials,
            AuthConstants.Scopes.UserImpersonate,
            AuthConstants.Scopes.UserView,
            AuthConstants.Scopes.UserProfileView,
            "crm.lead.read",
            "crm.lead.read-all",
            "crm.lead.create",
            "crm.lead.update",
            "crm.lead.assign",
            // Administrative console only. No webhook delivery or credential issuance scope.
            WebhookScopes.Read,
            WebhookScopes.Manage,
        };

        var credentialScopeIds = await dbContext.Scopes
            .Where(x => x.IsActive && credentialScopeCodes.Contains(x.Code))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        foreach (var scopeId in credentialScopeIds)
        {
            administratorRole.AssignScope(scopeId, assignedBy: null);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var userIds = await dbContext.UserRoles
            .Where(x => x.RoleId == administratorRole.Id)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var userId in userIds)
        {
            await permissionCache.RemoveAsync(userId, cancellationToken);
        }
    }

    private async Task AssignAllScopesToSuperUserAsync(CancellationToken cancellationToken)
    {
        var superUserRole = await dbContext
            .Roles.Include(x => x.Scopes)
            .FirstOrDefaultAsync(
                x => x.Name == AuthConstants.SystemRoles.SuperUser,
                cancellationToken
            );

        if (superUserRole is null)
        {
            return;
        }

        var activeScopeIds = await dbContext
            .Scopes.Where(x => x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        foreach (var scopeId in activeScopeIds)
        {
            superUserRole.AssignScope(scopeId, assignedBy: null);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var superUserIds = await dbContext.UserRoles
            .Where(x => x.RoleId == superUserRole.Id)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var userId in superUserIds)
        {
            await permissionCache.RemoveAsync(userId, cancellationToken);
        }
    }

    private async Task EnsurePricingWorkspaceScopeAsync(CancellationToken cancellationToken)
    {
        var pricingRole = await dbContext
            .Roles.Include(x => x.Scopes)
            .FirstOrDefaultAsync(
                x => x.Name == AuthConstants.SystemRoles.Pricing,
                cancellationToken
            );

        if (pricingRole is null)
        {
            return;
        }

        // Every member of the Pricing role may inspect and calculate market
        // suggestions. Applying, overriding and approving sales remain separately gated.
        var grantedCodes = PricingAverageScopes
            .Concat([PricingWorkspaceScope, CompetitorAnalysisScope, StorageFilesCreateScope, StorageFilesDownloadScope, "operations.pricing.quote.read", "operations.pricing.quote.link", "operations.quo.unlink", "operations.quo.replace", "pricing.idtra.search", "pricing.idtra.link", "pricing.rate.client-decision"])
            .ToArray();
        var grantedScopeIds = await dbContext.Scopes
            .Where(x => x.IsActive && grantedCodes.Contains(x.Code))
            .Select(x => new { x.Code, x.Id })
            .ToListAsync(cancellationToken);

        if (grantedScopeIds.Count != grantedCodes.Length)
        {
            throw new InvalidOperationException(
                "Faltan scopes requeridos para el rol Pricing (Average, análisis de competencia o Storage).");
        }

        foreach (var scope in grantedScopeIds)
        {
            pricingRole.AssignScope(scope.Id, assignedBy: null);
        }
        await dbContext.SaveChangesAsync(cancellationToken);

        // Only the four Average read/calculate permissions are base permissions.
        // Cost, tariff mutation, margin approval, and Auto Pricing apply/override/approve
        // continue to require their own explicitly assigned scopes.
        var pricingUserIds = await dbContext
            .UserRoles.Where(x => x.RoleId == pricingRole.Id)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        foreach (var userId in pricingUserIds)
        {
            await permissionCache.RemoveAsync(userId, cancellationToken);
        }
    }

    private async Task SeedSuperAdminAsync(CancellationToken cancellationToken)
    {
        if (
            string.IsNullOrWhiteSpace(_superAdmin.Email)
            || string.IsNullOrWhiteSpace(_superAdmin.UserName)
            || string.IsNullOrWhiteSpace(_superAdmin.Password)
        )
        {
            return;
        }

        var email = _superAdmin.Email.Trim().ToLowerInvariant();
        var userName = _superAdmin.UserName.Trim();
        var displayName = string.IsNullOrWhiteSpace(_superAdmin.DisplayName)
            ? userName
            : _superAdmin.DisplayName.Trim();

        var superUserRole = await dbContext.Roles.FirstOrDefaultAsync(
            x => x.Name == AuthConstants.SystemRoles.SuperUser,
            cancellationToken
        );

        if (superUserRole is null)
        {
            return;
        }

        var existingUser = await dbContext.Users
            .Include(x => x.Roles)
            .FirstOrDefaultAsync(
                x => x.Email == email || x.UserName == userName,
                cancellationToken
            );

        if (existingUser is not null)
        {
            existingUser.AssignRole(superUserRole.Id, assignedBy: null);
            await dbContext.SaveChangesAsync(cancellationToken);
            await permissionCache.RemoveAsync(existingUser.Id, cancellationToken);
            return;
        }

        var passwordHash = passwordHasher.Hash(_superAdmin.Password);

        var user = User.Create(
            userName,
            email,
            displayName,
            UserType.Internal,
            passwordHash,
            createdBy: null
        );

        user.AssignRole(superUserRole.Id, assignedBy: null);

        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await permissionCache.RemoveAsync(user.Id, cancellationToken);
    }
}
