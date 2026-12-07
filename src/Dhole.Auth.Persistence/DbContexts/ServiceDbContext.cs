using System.Text.Json;
using CustomCodeFramework.Core.Domain.Entities;
using CustomCodeFramework.Messaging.Inbox;
using CustomCodeFramework.Messaging.Outbox;
using CustomCodeFramework.Postgres.EntityFramework.Configurations;
using CustomCodeFramework.Postgres.EntityFramework.DbContexts;
using Dhole.Auth.Domain.Roles.Entities;
using Dhole.Auth.Domain.Scopes.Entities;
using Dhole.Auth.Domain.Sessions.Entities;
using Dhole.Auth.Domain.Users.Entities;
using Dhole.Auth.Persistence.Auditing;
using Dhole.Auth.Persistence.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Dhole.Auth.Persistence.DbContexts;

public sealed class ServiceDbContext(DbContextOptions<ServiceDbContext> options, IConfiguration? realtimeConfiguration = null)
    : AppDbContextBase(options)
{
    private const string SourceService = "DholeAuthService";

    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserScope> UserScopes => Set<UserScope>();

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RoleScope> RoleScopes => Set<RoleScope>();

    public DbSet<Scope> Scopes => Set<Scope>();
    public DbSet<Session> Sessions => Set<Session>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AddDomainEventsToOutbox();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        AddDomainEventsToOutbox();
        return base.SaveChanges();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("auth");

        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ServiceDbContext).Assembly);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
    }

    public void QueuePermissionRefresh(Guid userId)
    {
        if (AuthRealtimeInvalidation.IsEnabled(realtimeConfiguration))
            QueueSecurityEvent(userId, null, "refreshPermissions");
    }

    private void QueueSecurityEvent(Guid userId, Guid? sessionId, string action)
    {
        var eventId = Guid.NewGuid();
        var at = DateTimeOffset.UtcNow;
        var correlationId =
            (AuditExecutionContextAccessor.Current?.CorrelationId ?? eventId).ToString("D");
        OutboxMessages.Add(new OutboxMessage
        {
            EventId = eventId,
            EventType = AuthRealtimeInvalidation.SecurityType,
            EventName = AuthRealtimeInvalidation.SecurityType,
            SourceService = SourceService,
            PayloadJson = AuthRealtimeInvalidation.SerializeSecurity(
                eventId, userId, sessionId, action, correlationId, at),
            CorrelationId = correlationId,
            Status = OutboxMessageStatus.Pending,
            RetryCount = 0,
            CreatedAtUtc = at.UtcDateTime
        });
    }

    private void AddDomainEventsToOutbox()
    {
        var aggregateRoots = ChangeTracker
            .Entries()
            .Select(x => x.Entity)
            .OfType<AggregateRoot<Guid>>()
            .Where(x => x.DomainEvents.Count > 0)
            .ToList();

        if (aggregateRoots.Count == 0)
        {
            return;
        }

        var outboxMessages = new List<OutboxMessage>();

        foreach (var aggregateRoot in aggregateRoots)
        {
            if (aggregateRoot is User user &&
                AuthRealtimeInvalidation.IsEnabled(realtimeConfiguration) &&
                Entry(user).Property(u => u.SystemAccessMask).IsModified)
            {
                QueueSecurityEvent(user.Id, null, "forceLogout");
                var eventId = Guid.NewGuid();
                var at = DateTimeOffset.UtcNow;
                var correlationId =
                    (AuditExecutionContextAccessor.Current?.CorrelationId ?? eventId).ToString("D");
                outboxMessages.Add(new OutboxMessage
                {
                    EventId = eventId,
                    EventType = AuthRealtimeInvalidation.Type,
                    EventName = AuthRealtimeInvalidation.Type,
                    SourceService = SourceService,
                    PayloadJson = AuthRealtimeInvalidation.Serialize(
                        eventId, user.Id, AuthRealtimeInvalidation.NextVersionHint() - 1,
                        correlationId, at, new[] { "systemAccess" }),
                    CorrelationId = correlationId,
                    Status = OutboxMessageStatus.Pending,
                    RetryCount = 0,
                    CreatedAtUtc = at.UtcDateTime
                });
            }

            foreach (var domainEvent in aggregateRoot.DomainEvents)
            {
                var eventType = DomainEventOutboxMapper.GetEventType(domainEvent);
                var eventName = DomainEventOutboxMapper.GetEventName(domainEvent);
                var payloadJson = JsonSerializer.Serialize(domainEvent, domainEvent.GetType());
                var correlationId =
                    AuditExecutionContextAccessor.Current?.CorrelationId ?? Guid.NewGuid();

                outboxMessages.Add(
                    new OutboxMessage
                    {
                        EventId = domainEvent.EventId,
                        EventType = eventType,
                        EventName = eventName,
                        SourceService = SourceService,
                        PayloadJson = payloadJson,
                        HeadersJson = null,
                        CorrelationId = correlationId.ToString(),
                        Status = OutboxMessageStatus.Pending,
                        RetryCount = 0,
                        ErrorMessage = null,
                        CreatedAtUtc = DateTime.UtcNow,
                    }
                );

            }

            aggregateRoot.ClearDomainEvents();
        }

        OutboxMessages.AddRange(outboxMessages);
    }
}
