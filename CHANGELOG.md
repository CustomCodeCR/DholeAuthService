## [3.62.0] - 2026-12-31

- Agrega persistencia privada, migración y permisos de solo lectura para la apariencia en sesiones impersonadas.

## [3.61.2] - 2026-12-31

- Registra el permiso de lectura financiera de QUO para asignación explícita.

## [3.61.1] - 2026-12-29

- Deriva el permiso de gestión de urgencia de los roles activos autorizados, incluidas las cuentas existentes.

## [3.61.0] - 2026-12-24

- Agrega el permiso de urgencia para SuperAdmin, Jefe de Operaciones y Supervisor de Operaciones.

## [3.60.0] - 2026-12-24 (MINOR; candidato)

- Amplía los scopes existentes de bitácora privada a todos los equipos operativos elegibles, incluyendo Documentación, Finanzas e Inventarios. No concede edición general ni acceso global; Operations valida el recurso y propietario exacto. Sin migraciones ni cambios de Pricing, Dynamics o F10.

## [3.59.3] - 2026-12-23 (candidato)

- Corrige planificación de itinerarios y HUBs para operativos asignados de Origen, Tránsito y Destino, preparación sin checklist, asociación de consolidados por tramo, proyección de servicios operativos y tabla de carga sin superposición. Conserva ejecución por propietario, controles de compañía y auditoría/realtime. Sin migraciones, Dynamics ni F10. CI y validación autenticada pendientes.

## [3.59.2] - 2026-12-22 (candidato)

- Regresión de permisos efectivos directos de lectura global sin membresía ni permisos de edición.

## [3.59.1] - 2026-12-22 (candidato)

- Permiso específico para confirmar salida y zarpe, validación por responsabilidad operativa y empresa; bloqueo de QUO temporalmente configurable con recuperación idempotente. CI y staging pendientes.

## [3.59.0] - 2026-12-22 (candidato, no promover)

- Conceder eliminación documental explícita a miembros operativos con carga autorizada, sin ampliar permisos globales.
- Validación integral y CI pendientes.

## [3.58.3] - 2026-12-21 (candidato)

- Describir el alcance de edición de itinerarios: empresa propia y calendario global compartido de Pricing. Sin modificar asignaciones ni equivalencias de permisos.

## [3.58.2] - 2026-12-21 (candidato)

- Separar equivalencias históricas de itinerarios de permisos de calendario de Pricing, preservar permisos explícitos existentes y validar la independencia de scopes.
- CI y staging pendientes; sin validación autenticada de producción por autorización expresa.

## [3.58.1] - 2026-12-21 (candidato)

- Rechaza JWT delegados al Gateway cuando su snapshot de permisos difiere de los permisos efectivos actuales. Conserva la granularidad y las equivalencias existentes. CI y staging pendientes.

## [3.58.0] - 2026-12-21 (candidato)

- Catálogo y asignación inicial de permisos independientes para cambiar división y cuenta CRM de trámites operativos.

## [3.57.0] - 2026-12-20

- Permisos de mercancías y acceso al catálogo CABYS para roles operativos.

## [3.56.0] - 2026-12-19

- Grant existing document edit and logical deletion permissions to active Documentación memberships, without broad case or audit privileges.
- Add explicitly scoped internal lookup of historical document actor names, including inactive users retained in Auth, without exposing emails or usernames.
- Candidate: CI, staging and production pending.

## [3.55.1] - 2026-12-18

## [3.55.2] - 2026-12-18

- Correct international Central American FTL/LTL regional operational ownership; preserve Panama and other routes.


- Accept optional typed Glass activation and bounded opacity in the existing user theme preference patch; preserve owner-only authorization and profile realtime invalidation.

## [3.55.0] - 2026-12-18

- Cancelación terminal de expedientes IDTRA, release coordinado 7.17.0.

## [3.54.6] - 2026-12-18

- Grant company-wide case access to the existing Head and Operational Supervisor role aliases, with session permission refresh; no administrative or Pricing mutation grants.
- Candidate: CI and staging pending; production not authorized.

## [3.54.5] - 2026-12-18

- Reject operational Origin grants from obsolete Origin/Transit membership while preserving transversal leadership.
- Candidate only: CI and staging verification pending.

## [3.54.4] - 2026-12-17

- Derive a distinct general IDTRA edit permission from active execution-team memberships and operational leadership; retain independent assignment, aperture, finance, and documentary access rules.
- Candidate; CI, staging and production validation pending.

## [3.54.3] - 2026-12-17

- Preserve existing acceptance reader scope; document isolated technical credentials without adding seller permissions.
- Candidate only: fresh CI, authenticated staging and production recovery evidence pending.

## [3.54.2] - 2026-12-17

- Register the restricted CRM Operations acceptance reader scope without granting it to ordinary sellers.
- Incomplete candidate only; no merge, staging or production validation yet.

## [3.54.1] - 2026-12-17

- Candidate: retain existing documentary scopes in actual Documentation leadership memberships; no new scopes.

## [3.54.0] - 2026-12-17

- Reuse registered internal-note read/create grants for operational memberships; retain independent legacy Origin authorization.
- Candidate only; CI, previous release readiness, staging and production approval pending.

## [3.53.1] - 2026-12-17

- Grant documentary validation without implicit operational cost reads; retain existing scopes and team reconciliation.
- Candidate; CI and staging validation pending.

## [3.53.0] - 2026-12-17

- Register customer-status edit scope and derive it from operational team grants; reuse existing task action scopes.
- Candidate; compilation, CI and staging validation pending.

## [3.52.1] - 2026-12-16

- Clarify separate commercial status and linkage grants; grant existing Pricing commercial status scope independently of tariff editing.

## [3.52.0] - 2026-12-16

- Candidate: restrict quote link authorization to Pricing and SuperAdmin, register dedicated IDTRA search/link and unlink/replace scopes. Unlink/replace commands pending. CI and staging pending.

## [3.51.2] - 2026-12-16

- Derive scoped report preview rendering from document upload and enable origin supervisors to use authorized documentation. CI and staging pending.

## [3.51.1] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [3.51.0] - 2026-12-14

- Grant the dedicated operational cost catalog scope to authorized cost validators without broad Pricing access. Ecosystem 7.4.0; CI and staging pending.

## [3.50.4] - 2026-12-14

- Derive granular itinerary estimates/actuals and tracking observation scopes for active Panama operational memberships, without granting Transit department authority or other destination access. Ecosystem 7.1.1; CI and staging pending.

## [3.50.3] - 2026-12-14

- Add functional worker readiness from real outbox and Redis consumer processing cycles and existing native health checks; publish a bounded local snapshot without exposing network ports. CI and staging pending.

## [3.50.2] - 2026-12-13

- Accept bounded granular-scope JWT headers on Auth API, including system-access delegation. Staging uses develop infrastructure; validate oversized invalid bearer rejection without bypassing session or scope authorization. CI and staging pending.

## [3.50.1] - 2026-12-13 (reconciliation candidate)

- Reconcile master Auth deployment safeguards and health probes while preserving manual production approval for permission changes. Remove branch deletion; retain candidate environment preparation, permission migration, realtime user/security invalidation, and restore master version-notice Redis routing. CI and coordinated staging pending.

## [3.50.0] - 2026-12-13 (candidate batch 94)

- Register independent tabular report generation permission with explicit assignment only; do not inherit grants from generic authentication. CI pending.

## [3.49.0] - 2026-12-13 (candidate batch 93)

- Register nine independent AI catalog read scopes and migrate equivalent legacy grants once. Register five content analytics report scopes requiring explicit assignment; no automatic baseline grants. CI/staging pending.

## [3.48.0] - 2026-12-13 (candidate batch 92)

- Register 17 independent AI REST scopes with equivalent one-time legacy grant migration. Keep legacy scopes registered for older consumers and UI navigation; no new grants from unrelated capabilities. Extend migration assertions and verify no grant resurrection.

## [3.47.0] - 2026-12-13 (candidate batch 91)

- Register three independent DataExtraction realtime recovery capabilities and migrate existing extraction-view grants once; retain legacy grant for existing subscription checks. Correct four stale Pricing and baseline grant-count test expectations without weakening revocation checks. CI and staging pending.

## [3.46.0] - 2026-12-13 (candidate batch 90)

- Register fourteen independent DataExtraction email/document permissions without automatic baseline or unrelated legacy grants. Explicit assignment and staging review required.

## [3.45.0] - 2026-12-13 (candidate batch 89)

- Register eight independent Pricing scopes. Migrate conditional status and LCL read/create grants from explicit legacy sources; preserve revocable authenticated approval-history access and require explicit sensitive approval assignments. CI and staging pending.

## [3.44.0] - 2026-12-13 (candidate batch 88)

- Add seven independent Pricing dashboard and auxiliary endpoint scopes. Preserve exact legacy dashboard role/direct grants and aliases at introduction; five previously authenticated-only read/calculation grants remain explicitly revocable. CI and staging pending.

## [3.43.0] - 2026-12-13 (candidate batch 87)

- Add three independent operational quotation read scopes and migrate existing role/direct grants and authoritative team memberships. CI and staging pending.

## [3.42.0] - 2026-12-13 (candidate batch 86)

- Register 15 competitor tariff and analysis scopes from exact persisted legacy grants. Update cumulative migration expectations and add exact grant-source tests. CI and staging pending.

## [3.41.0] - 2026-12-13 (candidate batch 85)

- Register 16 granular core quotation scopes from exact legacy permissions. Preserve privileged server-side role restrictions; update cumulative tests and add exact source tests. CI and staging pending.

## [3.40.0] - 2026-12-13 (candidate batch 84)

- Register 17 Pricing–Dynamics synchronization scopes with exact persisted legacy grant sources. Keep administrative recovery restricted to the existing elevated security capability. Update cumulative migration tests and add exact source tests. CI and staging pending.

## [3.39.0] - 2026-12-13 (candidate batch 83)

- Register eight Pricing action scopes and derive grants only from existing capabilities. Correct exact rate-grant regression expectations from batch 82 and add source tests. CI and coordinated staging pending.

## [3.38.0] - 2026-12-13 (candidate batch 82)

- Register 13 specialized Pricing scopes, preserving prior alternative grants for CABYS. Extend exact cumulative migration assertions for eight batch 81 and three batch 82 read scopes, retaining revocation and unrelated-role checks. CI and staging pending.

## [3.37.0] - 2026-12-13 (candidate batch 81)

- Register 20 granular LCL endpoint scopes; preserve all original alternative grant sources without broadening write grants. Add exact source regression tests; CI and staging pending.

## [3.36.0] - 2026-12-13 (candidate batch 80)

- Register 17 imported-rate scopes and migrate only existing source permissions on introduction. Add catalog and migration-source regression tests; no expanded review grants. CI and staging pending.

## [3.35.0] - 2026-12-13 (candidate batch 79)

- Register 28 Pricing catalog and FTL tariff scopes and migrate existing grants from the exact prior permission; add isolated-source catalog regression tests. No new workspace write grants; CI and staging pending.

## [3.34.0] - 2026-12-13 (candidate batch 78)

- Register ten specialized Pricing cost and logistics-news scopes, backfill only their prior role/direct grants on introduction, and test source isolation. No workspace grant expansion; CI and staging pending.

## [3.33.1] - 2026-12-13 (batch 77 CI correction)

- Correct two cumulative migration integration test expectations to include exactly the two read-only Pricing comparison scopes introduced in batch 72 from pricing.rate.view. Preserve exact set checks, role separation, and revocation/idempotence assertions; no runtime grant changes.

## [3.33.0] - 2026-12-13 (candidate batch 76)

- Register eight independent Dynamics administrative scopes; migrate only existing dynamics.security.admin grants using the existing introduction-only mechanism. No new grant for normal Dynamics administrators. CI and staging pending.

## [3.32.1] - 2026-12-13 (batch 74 test correction)

- Align recovery authorization tests with the existing integration test project and framework. No runtime contract change.

## [3.32.0] - 2026-12-13 (candidate batch 74)

- Coordinate independent Storage and DataExtraction reseed credentials, validate both local configurations before seeding Auth and disable automatic redirects. Existing superuser confirmation retained; provision matching secrets before coordinated staging.

## [3.31.0] - 2026-12-13 (candidate batch 72)

- Register four exact rate comparison scopes, with introduction-only migration from rate view/create/update. Creation retains independent FCL import conversion authorization in Pricing. CI and staging pending.

## [3.30.0] - 2026-12-13 (candidate batch 71)

- Register nine exact Market Benchmark and Auto Pricing scopes and introduce grants from existing roles and direct assignments. CI and staging pending.

## [3.29.0] - 2026-12-13 (candidate batch 70)

- Register three independent general file and marketing upload scopes, migrate old create/download grants on introduction only. Technical DataExtraction credentials are intentionally not human scopes. CI and staging pending.

## [3.28.0] - 2026-12-13 (candidate batch 69)

- Register fifteen Dynamics administrative scopes. Backfill six standard and nine security-only permissions from the previous role/direct grants only at first introduction. Extend exact cumulative catalog and grant-boundary regression checks. CI and staging pending.

## [3.27.0] - 2026-12-13 (candidate batch 68)

- Register twelve Pricing visibility and reporting scopes, with one-time migration from existing commercial, seller assignment and reporting grants. Preserve selected/own/all data access and category-only report restrictions; no global visibility added by a new endpoint scope. CI and staging pending.

## [3.26.0] - 2026-12-13 (candidate batch 67)

- Register five granular protected document scopes in Storage and Operations. Preserve existing case-reader capabilities (including supervisor-owned notes and assigned stage/inventory ACLs) and derive only the two read capabilities from financial approval for the restricted receipt exception. Preserve role/direct and team-grant migration and existing per-resource controls. CI and staging pending.

## [3.25.1] - 2026-12-13 (candidate batch 66)

- Update exact cumulative SRM migration test expectations for the new origin tracking and case itinerary grants, including reseed after revocation. No grant logic changes.

## [3.25.0] - 2026-12-13 (candidate batch 66)

- Register 19 Operations transit, itinerary and transition scopes. Derive role/direct and team grants from prior operational capabilities, retaining backend conditional ACLs. Test exact scope mappings and team boundary preservation. CI/staging pending.

## [3.24.0] - 2026-12-13 (candidate batch 65)

- Register 19 CRM followup and reminder scopes. Migrate equivalent existing role/direct grants and calendar read-only role grants at introduction; preserve conditional activity permissions. Outbox and replay derive only from an existing active crm.reminder.replay grant, if present. CI/staging pending.

## [3.23.0] - 2026-12-13 (candidate batch 64)

- Register 39 Dynamics scopes, preserving previous administrator/security-administrator grant boundaries (23 ordinary and 16 security-only). Update exact cumulative grant tests. Correct batch 63 audit migration reseed expectation from 8 to 11 retained pricing role grants after revocation; no change to production grant logic. CI/staging pending.

## [3.22.1] - 2026-12-13 (candidate batch 63)

- Update four exact migration regression expectations for the 15 case.read scopes introduced in batch 62 and three rate.view request-read scopes from batch 63. Keep exact collection equality and unrelated-grant checks; no production authorization changes. Previous Auth CI 49120073995 compiled but failed these four assertions.

## [3.22.0] - 2026-12-13 (candidate batch 63)

- Register 30 request, lease and seller endpoint scopes and compatibility grants from their original capabilities; retain existing seller visibility and state rules. CI/staging pending.

## [3.21.2] - 2026-12-13 (candidate batch 62)

- Read the internal team grant mapping by reflection in the unit test without exposing implementation internals.

## [3.21.1] - 2026-12-13 (candidate batch 62)

- Fix catalog separator reported by Auth CI; retain all 22 grant mappings.

## [3.21.0] - 2026-12-13 (candidate batch 62)

- Register 22 Operations collaboration and document scopes. Migrate existing role/direct grants on introduction and extend team-derived projections with existing source scopes; retain resource ACL and original action predicates. No document review grant from upload alone.

## [3.20.0] - 2026-12-13 (candidate batch 61)

- Register 32 CRM endpoint scopes; migrate existing direct and role grants only on introduction. Preserve role-only calendar reads and legacy conjunctive checks. No new role-only writes.

## [3.19.0] - 2026-12-13 (candidate batch 57)

- Register 28 CRM endpoint scopes and migrate exact read/read-all and write capabilities without broadening portfolio visibility.

## [3.18.1] - 2026-12-13 (candidate batch 56)

- Reconcile exact migration expectations with the new Pricing and Operations grants while preserving revocation and grant-source checks.

## [3.18.0] - 2026-12-13 (candidate batch 56)

- Register 20 Operations endpoint scopes; migrate explicit grants and independently backfill team-projected grants.

## [3.17.0] - 2026-12-13 (candidate batch 55)

- Register 14 new Pricing scopes and migrate previous grants, including retention of the audit-history grant.

## [3.16.1] - 2026-12-12 (candidate batch 54)

- Correct visibility in Dynamics scope catalog test using the existing reflection pattern; verify catalog and equivalent role mappings.

## [3.16.0] - 2026-12-12 (candidate batch 54)

- Register 25 Dynamics admin scopes and migrate existing role/direct grants; 13 normal operations, 12 previously security-admin-only operations. Retain legacy grants for other consumers.

## [3.15.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 53: register 22 Agent runtime scopes and migrate equivalent existing grants once. Secondary legacy policies preserve prior conjunctions without expanding effective endpoint access.

## [3.14.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 52: Register 18 independent Agent execution, schedule and browser profile scopes and migrate equivalent existing role/user grants; preserve legacy scopes for remaining consumers. Add catalog and grant mapping assertions.

## [3.13.0] - 2026-12-12 (partial candidate; not deployable)

- Register 24 extraction configuration endpoint permissions and migrate equivalent existing role/direct grants once; extend catalog regression coverage.

## [3.12.0] - 2026-12-12 (partial candidate; not deployable)

- Register sixteen Agent endpoint scopes and migrate equivalent role/direct grants once. Retain legacy scopes for extraction profile and other unmigrated consumers.

## [3.11.1] - 2026-12-12 (partial candidate; not deployable)

- Make converging granular role/direct grant migrations duplicate-safe inside the existing transaction; add PostgreSQL regression for dashboard CRUD grants and revocation persistence.

## [3.11.0] - 2026-12-12 (partial candidate; not deployable)

- Register six additional Analytics endpoint scopes and migrate equivalent existing role/direct grants once. Workspace save migrates only from existing dashboard mutation permissions; owner and per-action controls remain mandatory.

## [3.10.1] - 2026-12-12 (partial candidate; not deployable)

- Seed equivalent granular webhook administrator defaults only at first scope introduction, including fresh databases where old grants do not yet exist. Do not restore revoked granular grants on subsequent seed runs.

## [3.10.0] - 2026-12-12 (partial candidate; not deployable)

- Register ten granular Integrations staff scopes and migrate equivalent legacy grants once. Mutations preserve the corresponding read prerequisite; provider ingress remains separate.

## [3.9.0] - 2026-12-12 (partial candidate; not deployable)

- Register six Analytics catalog scopes and migrate equivalent existing datasource query/manage role and direct grants once; retain legacy for unmigrated consumers.

## [3.8.0] - 2026-12-12 (partial candidate; not deployable)

- Require an exact Auth route inventory scope and the designated Gateway discovery machine identity; reject ordinary users, broad legacy management grants and wrong service markers. Keep the catalog metadata-only. Coordinate Gateway token issuance before promotion.

## [3.7.0] - 2026-12-12 (partial candidate; not deployable)

- Scope system-access checks and ordinary own-password changes independently. Preserve the mandatory password recovery path only for a server-verified active account/session and prohibit password mutation during impersonation. Keep login, refresh and session-bound impersonation exit independent of revocable business grants. Backfill two revocable baseline grants once.

## [3.6.0] - 2026-12-12 (partial candidate; not deployable)

- Separate five owner profile endpoints into independent read, preference edit, image read, image upload and image delete scopes. Preserve owner, active-account, impersonation, image validation and transactional outbox boundaries. Backfill revocable baseline grants once. Correct batch 30 test expectations for initial grants.

## [3.5.0] - 2026-12-12 (partial candidate; not deployable)

- Require an independent Auth user realtime-access endpoint scope and a separate cross-user/impersonation resource permission. Backfill revocable authenticated baseline grants and equivalent administrative role/direct grants only once. Keep targeted security-event delivery separate and retain existing record existence checks. Coordinated realtime staging validation pending.

## [3.4.0] - 2026-12-12 (partial candidate; not deployable)

- Separate database catalog, truncate and environment reseed authorization into three scopes. Migrate equivalent legacy role/direct grants once and preserve the system SuperUsuario checks, confirmation and existing maintenance safeguards. No maintenance operation is executed by this change.

## [3.3.0] - 2026-12-12 (partial candidate; not deployable)

- Separate three Operations directory, audit-actor and eligibility endpoints. Migrate equivalent role and direct grants once; preserve audit-derived team grants in the authoritative team projection, never as direct grants. Keep internal technical eligibility and all response filters unchanged.

## [3.2.0] - 2026-12-12 (partial candidate; not deployable)

- Separate five version-update notification endpoints into individual scopes. Introduce revocable personal grants through the existing one-time baseline migration; retain SuperUsuario checks for administrative operations and keep the existing transactional outbox unchanged.

## [3.1.0] - 2026-12-12 (partial candidate; not deployable)

- Add nine independent technical endpoint permissions through scoped service credentials. Preserve the shared-key compatibility mode until callers migrate; strict Scoped mode rejects legacy credentials. Do not add technical grants to human roles. Add policy contract tests and migration instructions. Owner realtime and security-event delivery remain unchanged pending end-to-end validation.

## [3.0.0] - 2026-12-12 (partial candidate; not deployable)

- Register three Operations Config endpoint scopes and migrate equivalent legacy role/direct grants once. Generalize existing team-projection backfill and authoritative membership policy for the three additional actions, preserving the original source responsibilities.

- Register three cross-module supplier queries. Migrate prior Pricing and origin role/direct grants once; backfill the authoritative origin team projection under the same advisory lock, invalidate affected users and keep future membership reconciliation authoritative.

- Register ten canonical supplier/finance/evaluation/contract scopes; migrate equivalent prior role and direct assignments once. Preserve read and replace as distinct bank permissions; no ordinary supplier role gains bank access.

- Register six supplier followup/route scopes; copy equivalent prior read/update role and direct grants once, retaining old grants for untouched consumers. Keep append-only history and no unrelated grants.

- Register four specialized SRM Config scopes and migrate equivalent prior supplier read/create role and direct grants once; no bank, route, or unrelated administration grants.

- Register two independent shared Config item selector/realtime ACL scopes; preserve previously authenticated access for existing and future users via revocable baseline grants, without Config administration rights.

- Register five independently revocable SignalR scopes; extend initial personal grants for existing and future users while retaining resource-owner authorization.

- Register four revocable personal inbox scopes, backfill existing non-deleted accounts only on introduction, and assign active defaults to new accounts in the persistence transaction.

- Register six granular notification message/history grants; migrate equivalent role and direct grants on introduction, without changing inbox or credential delivery policy.

- Register separate Gateway Operations realtime ticket and recovery scopes; migrate only equivalent prior case-read and realtime-read grants.

- Register 15 Gateway third-party administration scopes and copy equivalent existing role/direct grants once. Retain legacy discovery and webhook consumers until separately audited.

- Register three independent Gateway monitoring scopes and migrate existing monitoring grants; verify historical role aliases before staging.

- Segregate four session endpoints, impersonation start and administrative profile read with six independent scopes; preserve dual profile policy and session-bound impersonation exit. Migrate equivalent existing grants only.

- Segregate 25 administrative user, role and scope routes; migrate only equivalent existing grants. Retain dual-policy profile read, owner realtime and impersonation contracts pending separate review.

- Register 12 granular Storage endpoint scopes and migrate equivalent existing role/direct grants; preserve protected document ACL and existing anonymous-capable routes pending service identity review.

- Add 17 granular Config catalog permissions and one-time equivalent grants for existing roles and direct users. Shared authenticated selects/realtime migration remains pending.

- Register seven granular audit read scopes; migrate existing roles and direct grants without giving Pricing readers global audit access. Retain source grants pending consumer audit.
- Register six granular signature scopes; migrate existing role/direct grants once, including previously retired CMS equivalents; preserve revoked permissions and existing read prerequisites.
- Add ten report template and generation scopes; migrate existing grants on introduction and preserve still-used source scopes.
- Add six notification-template and three DataExtraction queue scopes. Copy corresponding existing role/direct grants only on first target introduction; retain old shared scopes pending consumer audit.
- Breaking candidate: split Courier into 13 endpoint scopes, migrate existing role and direct user grants transactionally, preserve custom role membership and queue permission refresh. Test notification requires explicit review. Do not merge before coordinated API/frontend/realtime changes and staging tests.

## [2.6.0] - 2026-12-12 (staging candidate)

- Define explicit regional inventory read, write and independent reconciliation scopes. Inventory membership grants inventory-only scopes; supervisors may reconcile. Add explicit Regional Costa Rica partial scope without full Costa Rica or Panama access.

## [2.5.0] - 2026-12-09 (candidate parcial)

- MINOR DH-20261209-SHARED-CONSOLIDATION-ITINERARIES-3300: permisos independientes de consulta y gestión de itinerarios de consolidados. Lectura por membresía operativa no financiera; gestión por Jefatura de Operaciones o asignación explícita. No concede acceso a tarifas ni amplía alcance de expedientes. Implementación coordinada, CI y staging pendientes.

## [2.4.1] - 2026-12-09

- PATCH DH-20261209-REGIONAL-ORIGIN-LAND-3294: concede gestión terrestre a Origen regional mediante membresía activa, conserva gestión centroamericana y revocación automática sin permisos globales. Ecosistema 3.29.4; CI y staging pendientes.

## [2.4.0] - 2026-12-07 · DH-20261207-OPERATIONS-2027-3100

- MINOR (partial candidate): country-specific Colombia and Curaçao membership permissions, land capability for the existing international origin teams and separately assigned read-only Pricing review status scope. No global grants or automatic staff provisioning. CI/staging pending.
- Add independent closure scopes for the Operations Head and a Finance Head membership restricted to FINANZAS. Financial operators receive case-scoped finance permissions only; no commercial rate mutation rights.
- Add country-scoped destination execution action and transit actuals scopes to their existing membership profiles; only the Operations Head receives itinerary preparation authority. API stage and tenant checks remain required.

## [2.3.0] - 2026-12-07 (candidate)

- Enforce account system grants during login, refresh and ERP impersonation; bind sessions to system and issue signed grant claims. Return granted system codes with generated credentials; deny issuance for users without access.

- Persist independent system grants for user create/update and list, preserve legacy ERP/Courier entry behavior in migration, and record changes in audit and realtime invalidation. Internal/External remains a backend identity classification for compatibility.

- Add a read-only administrator profile projection behind both user-view and dedicated profile-view scopes; reject impersonation, keep private owner write and image routes unchanged, and never return image bytes. Register the new scope for existing Administrator and SuperUsuario roles via the existing seed flow.

## [2.2.1] - 2026-12-07

- Grant existing system Administrator role the two webhook staff scopes for disabled subscription management; retain explicit scope authorization, cache invalidation and no grant to business roles or carrier clients.

## [2.2.0] - 2026-12-06

- Register separate least-privilege webhook management scope for disabled OAuth subscription drafts.

## [2.1.0] - 2026-12-06

- Add independent integrations.webhooks.read scope to the existing authorization catalog and SuperUsuario synchronization; no automatic grants to unrelated roles.

## [2.0.1] - 2026-12-04

- PATCH: execute transactional scope reconciliation through the configured EF Core execution strategy; discard tracked state on retry, preserve atomic grants and outbox, invalidate affected caches after commit. Regression coverage enables Npgsql retries. Ecosystem 3.0.1; CI and staging validation pending.

## [2.0.0] - 2026-12-04

- Replace retired CMS scope catalog with four corporate signature permissions; migrate equivalent existing grants in a transaction, remove obsolete grants and invalidate affected permission caches.

## [1.35.2] - 2026-12-04

- Release deleted user names and emails through partial PostgreSQL unique indexes; preserve historical users, audit and existing realtime/security events. Normalize email lookups and map concurrent live identity conflicts to existing validation responses. CI and staging pending.

## [1.35.1] - 2026-12-04

- Align the Courier deletion scope release with ecosystem 1.194.0 after concurrent monitoring release 1.193.0. No permission expansion for existing customized roles.

## [1.35.0] - 2026-12-04

- Register isolated Courier soft-delete permission; default grant to Courier Supervisor only, preserving least privilege. CI/staging pending.

## [1.34.0] - 2026-12-03

- Seed isolated Courier roles with least privilege and three administrative scopes. Preserve existing users, customized roles and DHOLE role grants. CI/staging pending.

## [1.33.0] - 2026-12-04

- Register Galago Courier locker scopes; candidate pending staging.

## [1.32.1] - 2026-12-03

- Route private profile invalidation through the existing Notifications Redis/SignalR channel on both environments; no visible notification and no image or preferences in the event. Requires coordinated staging verification.

## [1.32.0] - 2026-12-03

- Candidate: owner-only Auth user profile table, independent preference sections, bounded private raster images and transactional realtime invalidation. Web migration, coordinated release and staging validation remain pending.

## [1.31.3] - 2026-12-01

- Offload staging image build and existing predeploy tests to GitHub-hosted CI, verify exact commit artifacts and retain existing host lease and runtime validation. Candidate only; production unchanged.

## [1.31.2] - 2026-12-01

- Route staging and production to separate runner labels; guard host deployment with a worker-scoped shared lease; remove per-deploy image pruning. Preserve existing migrations, health checks and REST/realtime contracts.

## [1.31.1] - 2026-12-01

- Use persistent local base-image and BuildKit cache on automatic staging deployments; refresh upstream base images on manual runs. Bound infrastructure clone and pre-deployment image builds, preserve existing health and migration checks, and record end-to-end 300-second SLO including runner queue when available.

## [1.31.0] - 2026-12-01

- Register 17 explicit Analytics scopes; preserve concurrent Operations document permissions. No new role grants.

## [1.30.0] - 2026-12-01

- Concede operations.document.upload por membresía operativa activa, sujeto a la autorización de expediente y etapa en Operations. No concede permisos globales de Reports, eliminación ni administración. Validación staging pendiente.

## [1.29.0] - 2026-11-30

- Register Analytics foundation read scope without automatic grants; preserve 1.28.0 sales-integrity scopes. CI and staging pending.

## [1.28.0] - 2026-11-30 · DH-20261130-SALES-INTEGRITY-V2

- MINOR: registrar permiso independiente pricing.sale.withdraw en catálogo Auth sin concederlo automáticamente a roles operativos. Añadir permiso independiente pricing.sale.withdraw.notify para los dos destinatarios, sin conceder autorización de retiro. Asignación explícita, CI y staging pendientes.

## [1.27.0] - 2026-11-29

- Scope de validación de costos para Origen/Destino y jefaturas; consulta para los equipos operativos con acceso al expediente. No autoriza modificaciones de Pricing. CI/staging pendientes; producción no autorizada.

## [1.25.0] - 2026-11-28 (unpublished candidate)

## [1.26.0] - 2026-11-28

- Scopes de destino por país y sincronización de membresías de equipos; candidato pendiente de CI y staging.


- Add explicit operational document, transfer, itinerary and country scopes; no automatic grants.
- QA, tag verification, staging and scope acceptance pending; production not authorized.

## [1.24.0] - 2026-11-27

- MINOR: scopes operativos independientes para consulta/vínculo QUO, selección CRM, contactos logísticos y CABYS. Proyección por membresía de Aperturas y gerencia/jefatura; no otorga scopes comerciales generales. CI y staging pendientes.

## [1.23.0] - 2026-11-27

- MINOR candidato: permite crear expedientes a gerencia logística y jefatura operativa por membresía activa, conservando los demás límites de acceso. Pruebas añadidas; CI y staging pendientes.

## [1.22.0] - 2026-11-26

- MINOR candidato: cuatro roles de negocio no protegidos, catálogo de scopes operativos y separación de permisos de equipos. Proyección automática por membresía, compatibilidad de roles y scopes anteriores. CI y staging pendientes; borrado de trámites requiere implementación separada.

## [1.21.0] - 2026-11-26

- MINOR candidato: scopes derivados de responsabilidades explícitas de equipos operativos, lectura transversal de jefatura/gerencia y supervisión de origen; conserva permisos directos y roles independientes. CI y staging pendientes.

## [1.20.0] - 2026-11-26

- MINOR: permisos efectivos derivados de equipos activos de Operations. Proyección separada de roles y scopes directos, reconciliación versionada idempotente y eventos de actualización de permisos. CI y staging pendientes.

## [1.19.0] - 2026-11-26

- MINOR candidato: registra cinco scopes ya exigidos por Operations para edición de aperturas, actualización de Origen, costos y finanzas. Mantiene otorgamiento explícito de permisos, roles existentes y políticas de acceso. Prueba de catálogo ampliada; CI/staging pendientes.

## [1.18.0] - 2026-11-26

- MINOR: DH-20261126-PRICING-CATEGORY-REPORT. Scope pricing.rate.report.export para el reporte de tarifas por categoría, sin permisos operativos globales. CI y staging pendientes.

## [1.17.3] - 2026-11-25

- Return registered email for eligible Operations users only via existing service-key-protected endpoint. Public response unchanged; CI/staging pending.

## [1.17.2] - 2026-11-24

- PATCH: consulta interna autenticada por clave de servicio de elegibilidad de Operations, comparte exactamente el filtro de usuarios internos activos y scopes de revisión del endpoint existente. No otorga permisos.

## [1.17.1] - 2026-11-20 (DH-20261120-VERSION-NOTICE-500-362 · corrección HTTP 500 en preferencias de versiones)

- PATCH: ejecutar el cambio de preferencia global o individual y sus eventos outbox en la estrategia de reintentos Npgsql; la transacción iniciada manualmente sin esa estrategia provocaba HTTP 500 en staging.
- Se reconstruye el seguimiento de eventos entre reintentos sin generar notificaciones de bandeja.
- Misma API, permisos y SignalR. Release coordinado con DholeSystem y DholeWeb 1.107.1.

## [1.17.0] - 2026-11-20 (DH-20261120-VERSION-NOTICES-361 · preferencias de avisos de actualización)

- MINOR: endpoints autenticados para consultar/guardar la preferencia personal de avisos de nuevas versiones, y endpoints exclusivos de SuperUsuario para ajuste global o individual.
- Migración `auth.VersionUpdateNotificationSettings`; global=false impide avisos para todos. Eventos duraderos del Outbox se envían por Redis Streams a Notifications por destinatario validado (sin Clients.All) para actualizar sesiones mediante SignalR.
- DholeAuthService 1.16.2 → 1.17.0; DholeWeb/DholeSystem 1.107.0. Requiere CI, compilación, migración staging y pruebas de permisos. Producción no autorizada.

## [1.16.2] - 2026-11-19 (DH-20261119-OPS-TEAM-BULK-251 · Selección múltiple de equipos)

- PATCH: el directorio de usuarios de Operations reconoce los nombres históricos «Operativo Logisitico» y «Operativo Logistico» además de «Operativo Logístico» y «Supervisor Operativo»; no crea roles ni amplía permisos a otras áreas.
- Prueba de regresión para las variantes exactas del rol.
- DholeAuthService 1.16.1 → 1.16.2; ecosistema 1.94.0. Release coordinado con Auth, Operations, Web y System. CI y staging pendientes.

## [1.16.1] - 2026-11-19 (DH-20261119-OPS-ROLE-NAME-249 · rol existente de operaciones)

- PATCH: filtro de asignación de equipos reconoce exactamente el rol vigente «Operativo Logístico», junto con «Supervisor Operativo». No crea ni asigna roles ni modifica scopes.
- Prueba de regresión para ambos nombres; versión de ecosistema 1.92.1 coordinada con System y Web.

## [1.16.0] - 2026-11-19 (DH-20261119-OPS-AUDIT-ROLE-247 · Operaciones, auditoría y roles)

- MINOR: directorio y elegibilidad de equipos restringidos a usuarios internos activos con rol Operador Logístico o Supervisor Operativo; nombres de auditores consultables con operations.audit.read. Retira exactamente siete roles automáticos no solicitados, sus membresías y cachés, mediante baja lógica/auditoría. Scopes originales y demás roles conservados.
- Release coordinado DholeWeb/DholeSystem 1.89.0→1.91.0; Auth 1.15.0→1.16.0; Operations 0.9.0→0.10.0. Ecosistema 1.91.0. CI/staging y comprobación de producción obligatorias.

## [1.15.0] - 2026-11-19 (DH-20261119-OPERATIONS-SCOPES-CONTEXT-246 · Auth scopes y contexto empresarial Operations)

- MINOR: Operations muestra los 16 scopes con nombres explícitos en español y descripciones específicas en Auth; se conservan intactos los códigos existentes.
- Crea roles Operaciones · Administrador de equipos, Validador de Aperturas y Coordinación Origen con permisos mínimos, sin inscribir ni modificar usuarios automáticamente.
- Seed idempotente en Auth; los scopes se asignan manualmente a usuarios mediante roles existentes y las cachés de permisos se invalidan al reconciliarlos.
- DholeAuthService 1.14.0 → 1.15.0; ecosistema 1.78.0 → 1.90.0. Release coordinado con DholeOperationsService. CI/staging pendientes; producción no autorizada.

## [1.14.0] - 2026-11-17 (DH-20261117-OPS-DUAL-VALIDATION-208 · Auth Operations)

- MINOR: scopes Operations disponibles para asignación manual en Auth, sin crear cuentas, membresías ni grants nominales automáticos.
- Directorio de usuarios internos activos y consulta de elegibilidad protegidas con operations.team.manage; sin secretos ni datos de contacto.
- Auth 1.13.0 → 1.14.0; global 1.77.1 → 1.78.0.

## [1.13.0] - 2026-11-16
### Added
- Permisos explícitos `srm.supplier.bank.read` y `srm.supplier.bank.manage` para proteger la lectura y modificación de las cuentas bancarias del SRM.
- Release coordinado DH-20261116-SRM-SUPPLIER-FINANCE-176 (ecosistema 1.64.0); integración y staging pendientes.

## [1.12.0] - 2026-11-16 (Inventario protegido para API Manager)

- MINOR DH-20261116-API-ROUTES-DEFAULTS-165: expone catálogo runtime de rutas del servicio por JWT con scope integrations.thirdparty.manage; no habilita operaciones externas ni requiere Swagger en producción.
- Conserva autorización existente y oculta rutas internas, credenciales y health.

## [1.11.0] - 2026-11-16 (Permisos independientes LCL propios)

- MINOR DH-20261116-OWN-LCL-SCOPES-163: separa pricing.own-lcl-consolidation.create, .update y .view para asignación independiente mediante Auth; el permiso create ya no describe autorización de edición o lectura.
- Los nuevos scopes se incorporan al seed idempotente sin otorgar privilegios operativos automáticamente a todos los roles. La administración de roles y usuarios existente permite asignarlos.
- Auth 1.10.0 → 1.11.0; Pricing 1.21.0; Web 1.61.0; global 1.62.0.

## [1.10.0] - 2026-11-14 (API Manager discovery)

- MINOR: endpoint de inventario de rutas Auth protegido por JWT y permiso integrations.thirdparty.manage; sin publicación pública ni permisos adicionales.
- Release global Dhole 1.56.0, no modifica login ni sesiones.

## [1.9.3] - 2026-11-13

- PATCH DH-20261113-PRODUCTION-DEPLOY-SKIP-135: release coordinado para habilitar el job de producción de Auth en master; la rama develop ya carecía de exclusiones por mensaje de commit. Se preservan Docker, health, REST y realtime.
- Auth 1.9.2 → 1.9.3, CRM 1.28.2 → 1.28.3, Web 1.48.3 → 1.48.4, ecosistema 1.48.3 → 1.48.4. CI y staging requeridos; publicación solicitada por usuario el 2026-11-13.

## [1.9.2] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-ACL-134: release coordinado que refuerza la ACL de prospectos en la Bitácora CRM. Sin cambios adicionales de permisos: se conservan `crm.bitacora.read` y `crm.bitacora.read-all`.
- Auth 1.9.1 → 1.9.2; CRM 1.28.1 → 1.28.2; Web 1.48.2 → 1.48.3; ecosistema 1.48.2 → 1.48.3. CI y staging pendientes; producción no autorizada.

## [1.9.1] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-FILTER-133: sincronización universal de versionamiento para completar el release de Bitácora CRM (filtros de tipo visibles desde el primer acceso) tras la integración inicial 131, sin nuevas mutaciones en permisos o contratos del servicio.
- Auth 1.9.0 → 1.9.1; CRM 1.28.0 → 1.28.1; Web 1.48.0 → 1.48.2; ecosistema 1.48.0 → 1.48.2. Producción no autorizada.

## [1.9.0] - 2026-11-13

- MINOR DH-20261113-CRM-COMMERCIAL-LOG-131: scopes `crm.bitacora.read` y `crm.bitacora.read-all` para lectura de actividades comerciales completadas con ACL por vendedor, cliente y prospecto. Compatibilidad con `crm.activity.read` y `crm.activity.read-all` existentes; no se autoconceden permisos elevados.
- Auth 1.8.1 → 1.9.0; CRM 1.27.4 → 1.28.0; Web 1.47.4 → 1.48.0; ecosistema → 1.48.0. CI/staging pendientes, producción no autorizada.

## [1.8.1] - 2026-11-11

- PATCH DH-20261111-CRM-RESPONSIBLES-SCOPES-086: el directorio interno de responsables CRM filtra usuarios internos activos por crm.activity.read, crm.activity.read-all o crm.followup.manage, incluyendo permisos directos, heredados de roles activos y superusuarios. Ya no depende del nombre del rol Vendedor.
- Ecosistema Dhole 1.28.1; REST y SignalR conservados. CI/staging pendientes. Despliegue productivo no autorizado.

## [1.8.0] - 2026-11-10

- MINOR DH-20261110-CRM-ACCOUNT-CATEGORY-SCOPE-082: El catálogo de Auth registra crm.account.category.manage para autorizar la clasificación de clientes sin otorgarlo a vendedores por defecto.
- Pruebas CI, staging y autorización de producción pendientes.

## [1.7.0] - 2026-11-10

- MINOR DH-20261110-CRM-CONTACTS-SELLERS-078: amplía el directorio filtrado de vendedores para contemplar Vendedor, Vendedores, Vendedor Supervisor, Vendedor Jefe y SuperUsuario (solo usuarios internos activos).
- No cambia autorizaciones REST ni credenciales; continúa el filtrado seguro introducido en 1.6.4.

## [1.6.4] - 2026-11-10

- PATCH DH-20261110-CRM-SELLERS-COMMITMENTS-078: el directorio interno CRM devuelve únicamente usuarios activos con rol Vendedor/Vendedores vigente; la paginación y el filtro por nombre se aplican sobre vendedores autorizados.
- Versión global 1.20.1; conserva protección con clave de servicio, consultas REST existentes y notificaciones realtime. CI y staging pendientes.

## [1.6.3] - 2026-11-10

- PATCH DH-20261110-CRM-GLOBAL-AGENDAS-076: registra crm.activity.read-all en el catálogo Auth; SuperUsuario recibe el permiso mediante scopes efectivos. La lectura global adicional por combinación crm.account.read-all + crm.lead.read-all se valida en CRM. No amplía el directorio público.
- Release Dhole 1.19.5; compilación, CI y staging pendientes.

# Changelog

## [1.6.2] - 2026-11-10

- DH-20261110-CRM-PROSPECT-SELLER-072: agrega crm.lead.assign para asignación de prospectos en CRM; el rol Administrador recibe lectura total de prospectos, creación, edición y asignación, y acceso al directorio Auth para seleccionar vendedores.
- SuperUsuario obtiene el nuevo scope por el sembrado existente; vendedores normales sin cambios. Ecosistema Dhole 1.18.2.


## [1.6.1] - 2026-11-10

- DH-20261110-CRM-QUOTE-AUTH-SCOPES-070: registra `crm.quote.read` y `crm.quote.link` requeridos por cotizaciones vinculadas de prospectos CRM y Pricing.
- El seeder de Auth incorpora ambos scopes al rol SuperUsuario e invalida permisos efectivos en caché tras iniciar; sin bypass para usuarios normales.
- Release Dhole 1.18.0 coordinado, sin alterar los cambios de agendas/administradores de 1.6.0.


## [1.6.0] - 2026-11-10

- MINOR DH-20261110-CRM-ADMIN-CALENDAR-069: los administradores activos de Auth pueden consultar agendas, actividades, seguimientos, etiquetas y usuarios de todas las agendas CRM; vendedores conservan su aislamiento. El detalle de seguimientos periódicos muestra un título real y datos de la política existente, manteniendo minutas y acuerdos históricos cuando los hay.
- La autorización de lectura está validada desde Auth; crear, completar, cancelar y reprogramar mantienen permisos de escritura existentes. Componentes coordinados: Auth 1.6.0, CRM 1.8.0, Web 1.18.0, System 1.18.0. Staging/CI pendientes, producción no desplegada.

## [1.5.0] - 2026-11-09 (candidate: realtime crítico Auth/Notifications)

- MINOR: emitir eventos de seguridad por Outbox transaccional en cambios de usuario, bloqueos, contraseñas, permisos y revocación de sesiones concretas. Redis Streams mantiene evento minimal sin tokens ni datos privados.
- Ecosistema candidato 1.17.0, release `DH-20261109-RT-CRITICAL-056`. Sin merge a develop/master, despliegue o certificación WSS multiusuario. CI y staging pendientes.


## [1.4.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: Preserve existing producer contract and Outbox/REST integration for the NotificationsHub-based pilot.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories; CustomCodeFramework excluded. Release `rt-20261107-01`, isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging compile, deployment and post-deploy security audit pending; `develop`, `master` and production not changed by this candidate.


## [1.3.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH 1.13.15 ecosystem release alignment with F2/F6 AOF read-only checks and F10 branch-preservation fix. Service candidate unchanged; realtime flags OFF and gates F6–F10 not formally approved.



## [1.3.5] - 2026-11-08 (F9 candidate)

- PATCH de versionamiento universal Dhole 1.13.14. Excepción F3 limitada a revisión de código con pruebas TLS/WSS aisladas; sin aprobación de staging, cambios funcionales ni despliegue.



## [1.3.4] - 2026-11-08 (release candidato F3)

- Actualización PATCH de metadatos y versión global 1.13.13 asociada al ensayo automático HTTPS/WSS de Gateway, sin cambios funcionales adicionales; ramas principales intactas.



## [1.3.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.3.2 → 1.3.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.3.2] - 2026-11-08 (candidato F9, sin publicar)

- Sincroniza release global `rt-20261107-01` a `1.13.11` tras resolver los hallazgos de CI de Config, Reports y Gateway. Bump PATCH de DholeAuthService `1.3.1` a `1.3.2`, sin modificar REST, eventos, precios ni datos; flags realtime OFF y PR F9 aún DRAFT.



## [1.3.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeAuthService `1.3.0` → `1.3.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.



## [1.3.0] - 2026-11-08 (F6.04 candidato; sin publicar)

- Auth agrega invalidaciones mínimas y sin credenciales a su Outbox transaccional cuando cambian usuario, permisos o seguridad; no transmite nombres, emails, contraseñas, roles ni claims.
- Usa TokenVersion más uno para orden de recurso, no produce eventos por accesos exitosos (heartbeat) y crea un único evento por usuario por SaveChanges. El worker enruta al stream exclusivo dhole.auth.realtime.v1.
- Cambios apagados por flags de batch y release ID; la API REST y las políticas actuales permanecen intactas. Pruebas F6.04 de identidad, versión y banderas.
- Versión candidata del componente 1.2.1 → 1.3.0, global 1.13.0. Sin merges ni despliegue.


## [1.2.1] - 2026-11-05

- Estandariza los despliegues automáticos de staging (develop) y producción (master), sin autorización manual.
- Sincroniza la versión nativa y la versión global de Dhole mediante la validación SemVer.


### Notas conservadas de master


- Alinea el SemVer y deploys automáticos del componente al release Dhole 1.3.1.
- Actualiza metadatos nativos y mantiene despliegues a staging por develop y producción por master.


## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
