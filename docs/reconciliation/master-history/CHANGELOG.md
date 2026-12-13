## [2.3.0] - 2026-12-07 (candidate)

- Enforce account system grants during login, refresh and ERP impersonation; bind sessions to system and issue signed grant claims. Return granted system codes with generated credentials; deny issuance for users without access.

- Persist independent system grants for user create/update and list, preserve legacy ERP/Courier entry behavior in migration, and record changes in audit and realtime invalidation. Internal/External remains a backend identity classification for compatibility.

- Add a read-only administrator profile projection behind both user-view and dedicated profile-view scopes; reject impersonation, keep private owner write and image routes unchanged, and never return image bytes. Register the new scope for existing Administrator and SuperUsuario roles via the existing seed flow.

## [2.2.1] - 2026-12-07

- Grant existing system Administrator role the two webhook staff scopes for disabled subscription management; retain explicit scope authorization, cache invalidation and no grant to business roles or carrier clients.

## [2.2.0] - 2026-12-06

- Register separate least-privilege webhook management scope for disabled OAuth subscription drafts.

## [2.1.0] - 2026-12-06

- Register integrations.webhooks.read using the existing scope catalog and SuperUsuario synchronization. No unrelated role grants.

## [2.0.1] - 2026-12-04

- PATCH: execute transactional scope reconciliation through the configured EF Core execution strategy; discard tracked state on retry, preserve atomic grants and outbox, invalidate affected caches after commit. Regression coverage enables Npgsql retries. Ecosystem 3.0.1; CI and staging validation pending.

## [2.0.0] - 2026-12-04

- Replace retired CMS permission catalog with four corporate signature scopes. Preserve equivalent direct and role grants transactionally, remove obsolete grants, invalidate permission caches and queue gated realtime refresh events.

## [1.35.2] - 2026-12-04

- Release deleted user names and emails through partial PostgreSQL unique indexes; preserve historical users, audit and existing realtime/security events. Normalize email lookups and map concurrent live identity conflicts to existing validation responses. CI and staging pending.

## [1.35.1] - 2026-12-04

- Align the Courier deletion scope release with ecosystem 1.194.0 after concurrent monitoring release 1.193.0. No permission expansion for existing customized roles.

## [1.35.0] - 2026-12-04

- Register isolated Courier soft-delete permission; default grant to Courier Supervisor only, preserving least privilege. CI/staging pending.

## [1.34.0] - 2026-12-03

- Promote only Courier scope catalog and least-privilege role seeding; preserve unrelated production Auth behavior.

## [1.32.1] - 2026-12-03

- Promote persistent Auth profiles with private Notifications Redis/SignalR invalidation; no unrelated develop changes. Staging validation pending.

## [1.31.4] - 2026-12-01

- Production-only backport of hosted exact-image builds, host lease, dedicated runner and end-to-end SLO telemetry. Preserve the master business baseline and all existing production readiness checks. Pending coordinated validation.

## [1.28.0] - 2026-11-30 · DH-20261130-SALES-INTEGRITY-V2

- MINOR: registrar permiso independiente pricing.sale.withdraw en catálogo Auth sin concederlo automáticamente a roles operativos. Añadir permiso independiente pricing.sale.withdraw.notify para los dos destinatarios, sin conceder autorización de retiro. Asignación explícita, CI y staging pendientes.

## [1.18.0] - 2026-11-26

- MINOR: DH-20261126-PRICING-CATEGORY-REPORT. Scope pricing.rate.report.export para el reporte de tarifas por categoría, sin permisos operativos globales. Promoción selectiva desde develop; CI y staging pendientes de verificación.

## [1.17.1] - 2026-11-20 (DH-20261120-VERSION-NOTICE-500-362 · corrección HTTP 500 preferencias globales y personales)

- PATCH: PostgreSQL NpgsqlRetryingExecutionStrategy requiere que transacción y outbox se ejecuten dentro de Database.CreateExecutionStrategy().ExecuteAsync().
- Corrige guardado en /api/auth/version-update-notifications/global, /me y /users/{id}. Elimina entradas Outbox rastreadas al reintentar, sin cambios de contrato ni de permisos.
- Release coordinado con DholeWeb y DholeSystem 1.107.1.

## [1.17.0] - 2026-11-20 (DH-20261120-VERSION-NOTICES-361 · configuración de avisos de nuevas versiones)

- MINOR: preferencias persistentes globales e individuales; solo SuperUsuario puede modificar todos los usuarios o cuentas ajenas.
- Auth emite por Outbox y Redis Streams invalidaciones destinadas a grupos SignalR específicos de los usuarios. Migración auth.VersionUpdateNotificationSettings.
- Versión Auth 1.16.2 → 1.17.0, ecosistema 1.107.0. CI y pruebas multiusuario en staging requeridas antes de master.

## [1.16.2] - 2026-11-19 (DH-20261119-OPS-TEAM-BULK-251 · Selección múltiple de equipos)

- PATCH: el directorio de usuarios de Operations reconoce los nombres históricos «Operativo Logisitico» y «Operativo Logistico» además de «Operativo Logístico» y «Supervisor Operativo»; no crea roles ni amplía permisos a otras áreas.
- Prueba de regresión para las variantes exactas del rol.
- DholeAuthService 1.16.1 → 1.16.2; ecosistema 1.94.0. Release coordinado con Auth, Operations, Web y System. CI y staging pendientes.

## [1.16.1] - 2026-11-19 (DH-20261119-OPS-ROLE-NAME-248 · rol logístico existente)

- PATCH: Auth filtra correctamente al usuario con el rol existente «Operativo Logístico», junto con «Supervisor Operativo». No se crean roles ni se otorgan scopes automáticamente.
- Corrige la prueba de regresión y actualiza el ecosistema 1.91.1 con Web/System.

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

## [1.13.0] - 2026-11-16 (SRM banking permissions · master backport)

- MINOR DH-20261116-SRM-SUPPLIER-FINANCE-176: scopes explícitos `srm.supplier.bank.read` y `srm.supplier.bank.manage` para lectura y modificación restringida de cuentas bancarias del proveedor. Release coordinado con Config 1.8.0, Web 1.63.0 y System 1.64.0.
- Backport a master de funcionalidades SRM revisadas y compiladas en staging; autorización de producción otorgada expresamente el 16 de noviembre de 2026.

## [1.11.0] - 2026-11-16 (Permisos independientes LCL propios)

- MINOR DH-20261116-OWN-LCL-SCOPES-163: separa pricing.own-lcl-consolidation.create, .update y .view para asignación independiente mediante Auth; el permiso create ya no describe autorización de edición o lectura.
- Los nuevos scopes se incorporan al seed idempotente sin otorgar privilegios operativos automáticamente a todos los roles. La administración de roles y usuarios existente permite asignarlos.
- Auth 1.9.3 → 1.11.0; Pricing 1.21.0; Web 1.61.0; global 1.62.0.

## [1.9.3] - 2026-11-13

- PATCH DH-20261113-PRODUCTION-DEPLOY-SKIP-135: elimina la condición de exclusión por mensaje del job de producción. Push a master y ejecución manual activan el despliegue estándar de Auth; se conservan CI, Docker y health.
- Release coordinado: Auth 1.9.2 → 1.9.3, CRM 1.28.2 → 1.28.3, Web 1.48.3 → 1.48.4 y ecosistema 1.48.3 → 1.48.4. CI y staging antes de promover a producción. Usuario autorizó corregir y publicar el 2026-11-13.

## [1.9.2] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-ACL-134: release coordinado que asegura visibilidad de prospectos en Bitácora CRM. Se conservan scopes `crm.bitacora.read` y `crm.bitacora.read-all`, sin ampliar permisos.
- Auth 1.9.1 → 1.9.2; CRM 1.28.1 → 1.28.2; Web 1.48.2 → 1.48.3; ecosistema 1.48.2 → 1.48.3. Producción no autorizada.

## [1.9.1] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-FILTER-133: sincronización de versión de Auth/CRM con el ajuste del filtro de tipos de Bitácora de Web; sin cambios adicionales de permisos o contratos. Mantiene REST, realtime y ACL.
- Auth 1.9.0 → 1.9.1; CRM 1.28.0 → 1.28.1; Web 1.48.0 → 1.48.2; global 1.48.2. Producción no autorizada.

## [1.9.0] - 2026-11-13

- MINOR DH-20261113-CRM-COMMERCIAL-LOG-131: scopes `crm.bitacora.read` y `crm.bitacora.read-all` para consultar registros comerciales completados, con ACL por responsable, cuenta y prospecto; compatibilidad con `crm.activity.read`.
- Auth 1.8.1 → 1.9.0; CRM 1.27.4 → 1.28.0; Web 1.47.4 → 1.48.0; ecosistema 1.48.0. Producción no autorizada.

## [1.8.1] - 2026-11-11

- PATCH DH-20261111-CRM-RESPONSIBLES-SCOPES-086: directorio de responsables CRM filtrado por scopes efectivos crm.activity.read, crm.activity.read-all o crm.followup.manage, incluyendo permisos directos, roles activos y SuperUsuario, sin exigir rol Vendedor.
- Ecosistema Dhole 1.29.1. REST/SignalR conservados. CI y staging aprobados; promoción a master solicitada y autorizada.

## [1.8.0] - 2026-11-10

- MINOR DH-20261110-CRM-ACCOUNT-CATEGORY-SCOPE-082: El catálogo de Auth registra crm.account.category.manage para autorizar la clasificación de clientes sin otorgarlo a vendedores por defecto.
- Pruebas CI, staging y autorización de producción pendientes.

## [1.3.0] - 2026-11-10

- MINOR DH-20261110-CRM-CONTACTS-ROLE-MULTISELECT-079: El directorio CRM incluye exclusivamente usuarios internos activos con rol Vendedor, Vendedores, Vendedor Supervisor, Vendedor Jefe o SuperUsuario; filtrado previo a paginación.
- Se mantienen API REST y realtime existentes. Validación por CI y staging antes de confirmar despliegue.

## [1.2.6] - 2026-11-10

- PATCH DH-20261110-CRM-SELLERS-COMMITMENTS-078: el directorio interno CRM devuelve únicamente usuarios activos con rol Vendedor/Vendedores vigente; la paginación y el filtro por nombre se aplican sobre vendedores autorizados.
- Versión global 1.20.1; conserva protección con clave de servicio, consultas REST existentes y notificaciones realtime. CI y staging pendientes.

## [1.2.5] - 2026-11-10

- PATCH DH-20261110-CRM-GLOBAL-AGENDAS-076: incorpora crm.activity.read-all al catálogo de Auth y expone por canal interno autenticado el directorio de usuarios activos para la agenda CRM; no publica el directorio a clientes sin autorización.
- Release Dhole 1.19.5; CI y staging pendientes, sin autorización de producción.

# Changelog

## [1.2.4] - 2026-11-10

- Ajuste de referencia constante AuthConstants.Scopes.UserView para compilación de asignación de prospectos.

- DH-20261110-CRM-PROSPECT-SELLER-072: agrega crm.lead.assign para asignación de prospectos en CRM; el rol Administrador recibe lectura total de prospectos, creación, edición y asignación, y acceso al directorio Auth para seleccionar vendedores.
- SuperUsuario obtiene el nuevo scope por el sembrado existente; los vendedores normales no reciben permisos adicionales. Ecoversión Dhole 1.17.16.


## [1.2.2] - 2026-11-10

- DH-20261110-CRM-QUOTE-AUTH-SCOPES-070: registra `crm.quote.read` y `crm.quote.link` en el catálogo Auth, requerido por las cotizaciones del prospecto en CRM.
- Al arrancar, el sembrado de scopes y la asignación al rol SuperUsuario actualizan los permisos efectivos e invalidan su caché; usuarios normales conservan permisos explícitos.
- Ecosistema Dhole 1.17.15; sin modificaciones a CRM ni bypass de autorización.


## [1.2.1] - 2026-11-05

- Alinea el SemVer y deploys automáticos del componente al release Dhole 1.3.1.
- Actualiza metadatos nativos y mantiene despliegues a staging por develop y producción por master.

## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
