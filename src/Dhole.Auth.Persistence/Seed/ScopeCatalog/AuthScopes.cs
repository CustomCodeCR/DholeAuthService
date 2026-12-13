namespace Dhole.Auth.Persistence.Seed;

internal static class AuthScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create("auth.users.create", "Crear usuarios", "Permite crear usuarios."),
            ScopeCatalog.Create("auth.users.view", "Ver usuarios", "Permite ver usuarios."),
            ScopeCatalog.Create("auth.users.profile.view", "Ver preferencias de usuarios", "Permite consultar las preferencias guardadas de otro usuario, sin modificar el perfil ni acceder a las imágenes."),
            ScopeCatalog.Create(
                "auth.users.update",
                "Actualizar usuarios",
                "Permite actualizar usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.delete",
                "Eliminar usuarios",
                "Permite eliminar usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.set-active",
                "Activar/Inactivar usuarios",
                "Permite activar o inactivar usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.set-locked",
                "Bloquear/Desbloquear usuarios",
                "Permite bloquear o desbloquear usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.change-password",
                "Cambiar contraseña de usuarios",
                "Permite cambiar contraseñas de usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.send-credentials",
                "Enviar credenciales de usuarios",
                "Permite generar una contraseña temporal y enviar las credenciales de acceso a un usuario."
            ),
            ScopeCatalog.Create(
                "auth.users.impersonate",
                "Impersonar usuarios",
                "Permite iniciar una sesión temporal actuando como otro usuario sin conocer su contraseña, conservando la identidad real del operador para auditoría."
            ),
            ScopeCatalog.Create(
                "auth.users.roles.assign",
                "Asignar roles a usuarios",
                "Permite asignar roles a usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.roles.revoke",
                "Revocar roles de usuarios",
                "Permite revocar roles de usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.scopes.assign",
                "Asignar permisos a usuarios",
                "Permite asignar permisos directos a usuarios."
            ),
            ScopeCatalog.Create(
                "auth.users.scopes.revoke",
                "Revocar permisos de usuarios",
                "Permite revocar permisos directos de usuarios."
            ),
            ScopeCatalog.Create("auth.roles.create", "Crear roles", "Permite crear roles."),
            ScopeCatalog.Create("auth.roles.view", "Ver roles", "Permite ver roles."),
            ScopeCatalog.Create(
                "auth.roles.update",
                "Actualizar roles",
                "Permite actualizar roles."
            ),
            ScopeCatalog.Create("auth.roles.delete", "Eliminar roles", "Permite eliminar roles."),
            ScopeCatalog.Create(
                "auth.roles.set-active",
                "Activar/Inactivar roles",
                "Permite activar o inactivar roles."
            ),
            ScopeCatalog.Create(
                "auth.roles.scopes.assign",
                "Asignar permisos a roles",
                "Permite asignar permisos a roles."
            ),
            ScopeCatalog.Create(
                "auth.roles.scopes.revoke",
                "Revocar permisos de roles",
                "Permite revocar permisos de roles."
            ),
            ScopeCatalog.Create("auth.scopes.view", "Ver permisos", "Permite ver permisos."),
            ScopeCatalog.Create(
                "auth.scopes.set-active",
                "Activar/Inactivar permisos",
                "Permite activar o inactivar permisos."
            ),
            ScopeCatalog.Create("auth.sessions.view", "Ver sesiones", "Permite ver sesiones."),
            ScopeCatalog.Create(
                "auth.sessions.revoke",
                "Revocar sesiones",
                "Permite revocar sesiones."
            ),
            ScopeCatalog.Create(
                "auth.sessions.revoke-all",
                "Revocar todas las sesiones",
                "Permite revocar todas las sesiones de un usuario."
            ),
            ScopeCatalog.Create(
                "auth.database-maintenance.manage",
                "Administrar mantenimiento de bases de datos",
                "Permite consultar y ejecutar truncados controlados. El endpoint además exige el rol de sistema SuperUsuario."
            ),
            ScopeCatalog.Create("dhole.auth.users.realtime-access", "Auth · Validar acceso realtime a usuario", "Autoriza la comprobación de acceso a invalidaciones; para otros usuarios requiere un permiso adicional."),
            ScopeCatalog.Create("dhole.auth.users.realtime-access.others", "Auth · Validar acceso realtime a otros usuarios", "Autoriza el acceso realtime a otros usuarios y durante impersonación; requiere también el permiso del endpoint."),
            ScopeCatalog.Create("dhole.auth.profile.view", "Auth · Perfil · Consultar perfil propio", "Autoriza únicamente esta operación del propietario; conserva la prohibición de impersonación."),
            ScopeCatalog.Create("dhole.auth.profile.preferences.edit", "Auth · Perfil · Modificar preferencias propias", "Autoriza únicamente esta operación del propietario; conserva la prohibición de impersonación."),
            ScopeCatalog.Create("dhole.auth.profile.images.view", "Auth · Perfil · Consultar imágenes propias", "Autoriza únicamente esta operación del propietario; conserva la prohibición de impersonación."),
            ScopeCatalog.Create("dhole.auth.profile.images.edit", "Auth · Perfil · Actualizar imágenes propias", "Autoriza únicamente esta operación del propietario; conserva la prohibición de impersonación."),
            ScopeCatalog.Create("dhole.auth.profile.images.delete", "Auth · Perfil · Eliminar imágenes propias", "Autoriza únicamente esta operación del propietario; conserva la prohibición de impersonación."),
            ScopeCatalog.Create("dhole.auth.system-access.view", "Auth · Cuenta · Validar acceso al sistema", "Autoriza la operación de cuenta propia; conserva las comprobaciones de sesión y seguridad."),
            ScopeCatalog.Create("dhole.auth.account.password.edit", "Auth · Cuenta · Cambiar contraseña propia", "Autoriza la operación de cuenta propia; conserva las comprobaciones de sesión y seguridad."),
            ScopeCatalog.Create("dhole.auth.users.view", "Auth · Listar usuarios", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.roles.view", "Auth · Consultar roles asignados", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.scopes.view", "Auth · Consultar scopes directos", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.permissions.view", "Auth · Consultar permisos efectivos", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.create", "Auth · Crear usuario", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.edit", "Auth · Editar usuario", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.change-password", "Auth · Cambiar contraseña", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.send-credentials", "Auth · Enviar credenciales", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.set-active", "Auth · Activar o inactivar usuario", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.set-locked", "Auth · Bloquear o desbloquear usuario", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.delete", "Auth · Eliminar usuario", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.roles.assign", "Auth · Asignar roles", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.roles.revoke", "Auth · Revocar roles", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.scopes.assign", "Auth · Asignar scopes directos", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.users.scopes.revoke", "Auth · Revocar scopes directos", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.view", "Auth · Listar roles", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.select", "Auth · Consultar selector de roles", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.scopes.view", "Auth · Consultar scopes del rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.create", "Auth · Crear rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.edit", "Auth · Editar rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.set-active", "Auth · Activar o inactivar rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.delete", "Auth · Eliminar rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.scopes.assign", "Auth · Asignar scopes al rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.roles.scopes.revoke", "Auth · Revocar scopes del rol", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.scopes.select", "Auth · Consultar catálogo de scopes", "Autoriza exclusivamente la operación administrativa indicada."),
            ScopeCatalog.Create("dhole.auth.sessions.view", "Auth · Consultar sesiones", "Autoriza exclusivamente la operación indicada; conserva las demás restricciones de seguridad."),
            ScopeCatalog.Create("dhole.auth.sessions.view-active", "Auth · Consultar sesiones activas", "Autoriza exclusivamente la operación indicada; conserva las demás restricciones de seguridad."),
            ScopeCatalog.Create("dhole.auth.sessions.revoke", "Auth · Revocar sesión", "Autoriza exclusivamente la operación indicada; conserva las demás restricciones de seguridad."),
            ScopeCatalog.Create("dhole.auth.sessions.revoke-all", "Auth · Revocar sesiones de usuario", "Autoriza exclusivamente la operación indicada; conserva las demás restricciones de seguridad."),
            ScopeCatalog.Create("dhole.auth.users.impersonate", "Auth · Iniciar impersonación", "Autoriza exclusivamente la operación indicada; conserva las demás restricciones de seguridad."),
            ScopeCatalog.Create("dhole.auth.users.profile.view", "Auth · Consultar preferencias administrativas", "Autoriza exclusivamente la operación indicada; conserva las demás restricciones de seguridad."),
            ScopeCatalog.Create("dhole.auth.version-update-notifications.me.view", "Auth · Versiones · Consultar preferencias propias", "Autoriza exclusivamente la operación indicada; conserva las restricciones de propietario o SuperUsuario."),
            ScopeCatalog.Create("dhole.auth.version-update-notifications.me.edit", "Auth · Versiones · Modificar preferencias propias", "Autoriza exclusivamente la operación indicada; conserva las restricciones de propietario o SuperUsuario."),
            ScopeCatalog.Create("dhole.auth.version-update-notifications.users.view", "Auth · Versiones · Consultar preferencias de otro usuario", "Autoriza exclusivamente la operación indicada; conserva las restricciones de propietario o SuperUsuario."),
            ScopeCatalog.Create("dhole.auth.version-update-notifications.users.edit", "Auth · Versiones · Modificar preferencias de otro usuario", "Autoriza exclusivamente la operación indicada; conserva las restricciones de propietario o SuperUsuario."),
            ScopeCatalog.Create("dhole.auth.version-update-notifications.global.edit", "Auth · Versiones · Modificar configuración global", "Autoriza exclusivamente la operación indicada; conserva las restricciones de propietario o SuperUsuario."),
            ScopeCatalog.Create("dhole.auth.operations-directory.view", "Auth · Operations · Consultar directorio operativo", "Autoriza exclusivamente la consulta indicada; conserva filtros de elegibilidad y visibilidad de datos."),
            ScopeCatalog.Create("dhole.auth.operations-audit-actors.view", "Auth · Operations · Consultar actores de auditoría", "Autoriza exclusivamente la consulta indicada; conserva filtros de elegibilidad y visibilidad de datos."),
            ScopeCatalog.Create("dhole.auth.operations-eligibility.view", "Auth · Operations · Consultar elegibilidad de usuario", "Autoriza exclusivamente la consulta indicada; conserva filtros de elegibilidad y visibilidad de datos."),
            ScopeCatalog.Create("dhole.auth.database-maintenance.catalog.view", "Auth · Mantenimiento · Consultar catálogo de bases", "Autoriza exclusivamente esta operación; conserva la exigencia de SuperUsuario y las protecciones existentes."),
            ScopeCatalog.Create("dhole.auth.database-maintenance.truncate", "Auth · Mantenimiento · Truncar datos", "Autoriza exclusivamente esta operación; conserva la exigencia de SuperUsuario y las protecciones existentes."),
            ScopeCatalog.Create("dhole.auth.database-maintenance.reseed-environment", "Auth · Mantenimiento · Regenerar datos del ambiente", "Autoriza exclusivamente esta operación; conserva la exigencia de SuperUsuario y las protecciones existentes."),
        ];
}
