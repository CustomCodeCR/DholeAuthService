namespace Dhole.Auth.Persistence.Seed;

internal static class AgentScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "agent.providers.view",
                "Ver proveedores Agent",
                "Permite consultar navieras y proveedores configurados en Dhole Agent."
            ),
            ScopeCatalog.Create(
                "agent.providers.manage",
                "Administrar proveedores Agent",
                "Permite crear, actualizar, activar e inactivar navieras y proveedores de Dhole Agent."
            ),
            ScopeCatalog.Create(
                "agent.definitions.view",
                "Ver definiciones Agent",
                "Permite consultar las definiciones de extracción disponibles en Dhole Agent."
            ),
            ScopeCatalog.Create(
                "agent.definitions.manage",
                "Administrar definiciones Agent",
                "Permite crear, actualizar, activar e inactivar definiciones de extracción."
            ),
            ScopeCatalog.Create(
                "agent.credentials.view",
                "Ver credenciales Agent",
                "Permite consultar las referencias de credenciales configuradas para proveedores Agent."
            ),
            ScopeCatalog.Create(
                "agent.credentials.manage",
                "Administrar credenciales Agent",
                "Permite crear, actualizar, activar e inactivar referencias de credenciales para proveedores Agent."
            ),
            ScopeCatalog.Create(
                "agent.credentials.verify",
                "Verificar credenciales Agent",
                "Permite verificar las credenciales configuradas para proveedores de Dhole Agent."
            ),
            ScopeCatalog.Create(
                "agent.routes.manage",
                "Administrar rutas de extracción Agent",
                "Permite consultar, crear, actualizar y eliminar las rutas de un perfil de extracción."
            ),
            ScopeCatalog.Create(
                "agent.equipment.manage",
                "Administrar equipos de extracción Agent",
                "Permite consultar, crear, actualizar y eliminar los equipos y contenedores de un perfil de extracción."
            ),
            ScopeCatalog.Create(
                "agent.capture-rules.manage",
                "Administrar reglas de captura Agent",
                "Permite consultar, crear, actualizar, eliminar y probar las reglas de captura de endpoints de un perfil de extracción."
            ),
            ScopeCatalog.Create(
                "agent.extraction-fields.manage",
                "Administrar campos de extracción Agent",
                "Permite consultar, crear, actualizar y eliminar los campos de un perfil de extracción."
            ),
            ScopeCatalog.Create(
                "agent.prompts.manage",
                "Administrar prompts de extracción Agent",
                "Permite generar la vista previa del prompt de un perfil de extracción."
            ),
            ScopeCatalog.Create(
                "agent.browser-profiles.view",
                "Ver perfiles de navegador Agent",
                "Permite consultar el estado de los perfiles de navegador persistentes."
            ),
            ScopeCatalog.Create(
                "agent.browser-profiles.authenticate",
                "Autenticar perfiles de navegador Agent",
                "Permite iniciar o renovar la autenticación de perfiles de navegador."
            ),
            ScopeCatalog.Create(
                "agent.schedules.view",
                "Ver programaciones Agent",
                "Permite consultar las extracciones programadas de Dhole Agent."
            ),
            ScopeCatalog.Create(
                "agent.schedules.create",
                "Crear programaciones Agent",
                "Permite programar nuevas extracciones automáticas."
            ),
            ScopeCatalog.Create(
                "agent.schedules.update",
                "Actualizar programaciones Agent",
                "Permite modificar, activar o inactivar programaciones existentes."
            ),
            ScopeCatalog.Create(
                "agent.schedules.delete",
                "Eliminar programaciones Agent",
                "Reserva el permiso para eliminar programaciones Agent cuando la operación esté habilitada."
            ),
            ScopeCatalog.Create(
                "agent.schedules.execute",
                "Ejecutar programaciones Agent",
                "Permite disparar manualmente una programación configurada."
            ),
            ScopeCatalog.Create(
                "agent.executions.view",
                "Ver ejecuciones Agent",
                "Permite consultar el historial y estado de las extracciones ejecutadas."
            ),
            ScopeCatalog.Create(
                "agent.executions.create",
                "Crear ejecuciones Agent",
                "Permite iniciar extracciones manuales desde Dhole Agent."
            ),
            ScopeCatalog.Create(
                "agent.executions.cancel",
                "Cancelar ejecuciones Agent",
                "Permite cancelar extracciones Agent pendientes o en ejecución."
            ),
            ScopeCatalog.Create("dhole.agent.providers.view", "Agent · Consultar proveedores", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.providers.view-detail", "Agent · Consultar detalle de proveedores", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.providers.create", "Agent · Crear proveedores", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.providers.edit", "Agent · Editar proveedores", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.providers.set-active", "Agent · Activar/desactivar proveedores", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.definitions.view", "Agent · Consultar definiciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.definitions.view-detail", "Agent · Consultar detalle de definiciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.definitions.create", "Agent · Crear definiciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.definitions.edit", "Agent · Editar definiciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.definitions.set-active", "Agent · Activar/desactivar definiciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.credentials.view", "Agent · Consultar credenciales", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.credentials.view-detail", "Agent · Consultar detalle de credenciales", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.credentials.create", "Agent · Crear credenciales", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.credentials.edit", "Agent · Editar credenciales", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.credentials.set-active", "Agent · Activar/desactivar credenciales", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.credentials.verify", "Agent · Verificar credenciales", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.view", "Agent · Consultar perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.view-detail", "Agent · Consultar detalle de perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.create", "Agent · Crear perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.edit", "Agent · Editar perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.set-active", "Agent · Activar/desactivar perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.delete", "Agent · Eliminar perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-profiles.prompt-preview", "Agent · Previsualizar prompt de perfiles de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.routes.view", "Agent · Consultar rutas", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.routes.create", "Agent · Crear rutas", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.routes.edit", "Agent · Editar rutas", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.routes.delete", "Agent · Eliminar rutas", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.equipment.view", "Agent · Consultar equipos", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.equipment.create", "Agent · Crear equipos", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.equipment.edit", "Agent · Editar equipos", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.equipment.delete", "Agent · Eliminar equipos", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.capture-rules.view", "Agent · Consultar reglas de captura", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.capture-rules.create", "Agent · Crear reglas de captura", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.capture-rules.edit", "Agent · Editar reglas de captura", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.capture-rules.delete", "Agent · Eliminar reglas de captura", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.capture-rules.test", "Agent · Probar reglas de captura", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-fields.view", "Agent · Consultar campos de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-fields.create", "Agent · Crear campos de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-fields.edit", "Agent · Editar campos de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.extraction-fields.delete", "Agent · Eliminar campos de extracción", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.browser-profiles.view", "Agent · Consultar perfiles de navegador", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.browser-profiles.view-detail", "Agent · Consultar detalle de perfil de navegador", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.browser-profiles.create", "Agent · Crear perfiles de navegador", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.browser-profiles.authenticate", "Agent · Autenticar perfil de navegador", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.browser-profiles.repair-session", "Agent · Reparar sesión de navegador", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.schedules.view", "Agent · Consultar programaciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.schedules.view-detail", "Agent · Consultar detalle de programación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.schedules.create", "Agent · Crear programaciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.schedules.edit", "Agent · Editar programación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.schedules.set-active", "Agent · Activar/desactivar programación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.schedules.execute", "Agent · Ejecutar programación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.view", "Agent · Consultar ejecuciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.view-detail", "Agent · Consultar detalle de ejecución", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.view-prompt", "Agent · Consultar prompt de ejecución", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.view-result", "Agent · Consultar resultado de ejecución", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.create", "Agent · Crear ejecución", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.cancel", "Agent · Cancelar ejecución", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.executions.cancel-queued", "Agent · Cancelar ejecuciones en cola", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-circuit.view", "Agent · Consultar circuito", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-profiles.view-health", "Agent · Consultar salud de perfil", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.view", "Agent · Consultar autenticaciones standby", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-operations.view", "Agent · Consultar operaciones Maersk", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-executions.view-waiting", "Agent · Consultar ejecuciones en espera", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.runtime-generations.view", "Agent · Consultar generaciones", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.runtime-actions.view", "Agent · Consultar acciones de runtime", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-circuit.viewer-access", "Agent · Abrir visor activo", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-circuit.verify-session", "Agent · Verificar sesión activa", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-circuit.reset", "Agent · Restablecer circuito", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-alerts.acknowledge", "Agent · Reconocer alerta", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.maersk-executions.resume", "Agent · Reanudar ejecución", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.runtime-generations.register", "Agent · Registrar generación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.runtime-generations.request-change", "Agent · Solicitar cambio de generación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.runtime-generations.edit-rule", "Agent · Editar regla de generación", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.runtime-actions.execute", "Agent · Ejecutar acción de runtime", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.viewer-access", "Agent · Abrir visor standby", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.view-credentials", "Agent · Consultar credenciales standby", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.prepare", "Agent · Preparar autenticación standby", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.inspect", "Agent · Inspeccionar autenticación standby", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.restart", "Agent · Reiniciar autenticación standby", "Autoriza únicamente la acción especificada."),
            ScopeCatalog.Create("dhole.agent.standby-authentication.complete", "Agent · Completar autenticación standby", "Autoriza únicamente la acción especificada."),
        ];
}
