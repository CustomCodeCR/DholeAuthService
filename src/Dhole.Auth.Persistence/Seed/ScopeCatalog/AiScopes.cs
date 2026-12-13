namespace Dhole.Auth.Persistence.Seed;

internal static class AiScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            // Connections
            ScopeCatalog.Create(
                "ai.connection.create",
                "Crear conexiones de IA",
                "Permite crear conexiones con proveedores de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.connection.view",
                "Ver conexiones de IA",
                "Permite consultar conexiones con proveedores de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.connection.update",
                "Actualizar conexiones de IA",
                "Permite modificar conexiones con proveedores de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.connection.delete",
                "Eliminar conexiones de IA",
                "Permite eliminar conexiones con proveedores de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.connection.set-active",
                "Activar/Inactivar conexiones de IA",
                "Permite activar o inactivar conexiones con proveedores de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.connection.test",
                "Probar conexiones de IA",
                "Permite verificar la conectividad con proveedores de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.connection.discover-models",
                "Descubrir modelos de IA",
                "Permite consultar los modelos disponibles en una conexión de inteligencia artificial."
            ),

            // Models
            ScopeCatalog.Create(
                "ai.model.create",
                "Crear modelos de IA",
                "Permite registrar modelos de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.model.view",
                "Ver modelos de IA",
                "Permite consultar modelos de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.model.update",
                "Actualizar modelos de IA",
                "Permite modificar modelos de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.model.delete",
                "Eliminar modelos de IA",
                "Permite eliminar modelos de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.model.set-active",
                "Activar/Inactivar modelos de IA",
                "Permite activar o inactivar modelos de inteligencia artificial."
            ),

            // Profiles
            ScopeCatalog.Create(
                "ai.profile.create",
                "Crear perfiles de IA",
                "Permite crear perfiles de ejecución de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.profile.view",
                "Ver perfiles de IA",
                "Permite consultar perfiles de ejecución de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.profile.update",
                "Actualizar perfiles de IA",
                "Permite modificar perfiles de ejecución de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.profile.delete",
                "Eliminar perfiles de IA",
                "Permite eliminar perfiles de ejecución de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.profile.set-active",
                "Activar/Inactivar perfiles de IA",
                "Permite activar o inactivar perfiles de ejecución de inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.profile.configure-models",
                "Configurar modelos de perfiles de IA",
                "Permite configurar los modelos principales y de respaldo de un perfil de inteligencia artificial."
            ),

            // Prompt templates
            ScopeCatalog.Create(
                "ai.prompt-template.create",
                "Crear plantillas de prompt",
                "Permite crear plantillas de prompt para inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.prompt-template.view",
                "Ver plantillas de prompt",
                "Permite consultar plantillas de prompt para inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.prompt-template.update",
                "Actualizar plantillas de prompt",
                "Permite modificar plantillas de prompt para inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.prompt-template.delete",
                "Eliminar plantillas de prompt",
                "Permite eliminar plantillas de prompt para inteligencia artificial."
            ),
            ScopeCatalog.Create(
                "ai.prompt-template.set-active",
                "Activar/Inactivar plantillas de prompt",
                "Permite activar o inactivar plantillas de prompt para inteligencia artificial."
            ),

            // Executions
            ScopeCatalog.Create(
                "ai.execution.view",
                "Ver ejecuciones de IA",
                "Permite consultar ejecuciones de inteligencia artificial y sus intentos."
            ),
            ScopeCatalog.Create(
                "ai.execution.execute",
                "Ejecutar inteligencia artificial",
                "Permite ejecutar chat, respuestas estructuradas y embeddings."
            ),
            ScopeCatalog.Create(
                "ai.execution.cancel",
                "Cancelar ejecuciones de IA",
                "Permite cancelar ejecuciones de inteligencia artificial."
            ),
            ScopeCatalog.Create("dhole.ai.executions.view", "AI · Consultar ejecuciones", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.executions.view-detail", "AI · Consultar detalle de ejecución", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.operations.view-state", "AI · Consultar estado operativo", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.jobs.search", "AI · Buscar trabajos", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.executions.chat", "AI · Ejecutar chat", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.executions.structured", "AI · Ejecutar respuesta estructurada", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.executions.embeddings", "AI · Generar embeddings", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.executions.chat-file", "AI · Analizar archivo con chat", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.executions.cancel", "AI · Cancelar ejecución", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.jobs.cancel", "AI · Cancelar trabajo", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.jobs.retry", "AI · Reintentar trabajo", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.redis.clear-pending", "AI · Limpiar pendientes Redis", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.redis.trim", "AI · Recortar stream Redis", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.mongo.purge-execution-snapshots", "AI · Purgar snapshots Mongo", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.ollama.unload-model", "AI · Descargar modelo de memoria Ollama", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.logistics.nearest-ports", "AI · Recomendar puertos cercanos", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.logistics.analyze-news", "AI · Analizar noticia logística", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.connections.view", "AI · Consultar conexiones", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.connections.view-detail", "AI · Consultar detalle de conexión", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.models.view", "AI · Consultar modelos", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.models.view-detail", "AI · Consultar detalle de modelo", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.profiles.view", "AI · Consultar perfiles", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.profiles.view-detail", "AI · Consultar detalle de perfil", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.profiles.view-by-key", "AI · Consultar perfil por clave", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.prompt-templates.view", "AI · Consultar plantillas de prompts", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.ai.prompt-templates.view-detail", "AI · Consultar detalle de plantilla", "Autoriza únicamente la operación indicada."),
        ];
}
