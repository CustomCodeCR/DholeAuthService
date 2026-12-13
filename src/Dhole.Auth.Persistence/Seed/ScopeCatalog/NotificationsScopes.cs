namespace Dhole.Auth.Persistence.Seed;

internal static class NotificationsScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
        [
            ScopeCatalog.Create(
                "notifications.messages.create",
                "Crear notificaciones",
                "Permite crear notificaciones inmediatas y programadas para cualquiera de los canales habilitados."
            ),
            ScopeCatalog.Create(
                "notifications.messages.view",
                "Ver notificaciones",
                "Permite consultar notificaciones, destinatarios, estados e intentos de entrega."
            ),
            ScopeCatalog.Create(
                "notifications.templates.manage",
                "Administrar plantillas de notificación",
                "Permite crear, modificar, activar, desactivar y eliminar plantillas de notificación."
            ),
            ScopeCatalog.Create(
                "notifications.history.view",
                "Ver historial de notificaciones",
                "Permite consultar el historial por entidad y por destinatario."
            ),
            ScopeCatalog.Create("dhole.notifications.templates.view", "Notificaciones · Plantillas · Consultar listado", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.templates.view-detail", "Notificaciones · Plantillas · Consultar detalle", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.templates.create", "Notificaciones · Plantillas · Crear", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.templates.edit", "Notificaciones · Plantillas · Editar", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.templates.set-active", "Notificaciones · Plantillas · Activar o desactivar", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.templates.delete", "Notificaciones · Plantillas · Eliminar", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.messages.create", "Notificaciones · Crear notificación", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.messages.view", "Notificaciones · Consultar mensajes", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.messages.view-detail", "Notificaciones · Consultar detalle", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.messages.cancel", "Notificaciones · Cancelar notificación", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.history.entity.view", "Notificaciones · Consultar historial por entidad", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.history.recipient.view", "Notificaciones · Consultar historial por destinatario", "Autoriza únicamente la operación indicada."),
            ScopeCatalog.Create("dhole.notifications.inbox.view", "Notificaciones · Consultar bandeja personal", "Permite exclusivamente la acción sobre notificaciones del usuario autenticado."),
            ScopeCatalog.Create("dhole.notifications.inbox.unread-count.view", "Notificaciones · Consultar contador propio", "Permite exclusivamente la acción sobre notificaciones del usuario autenticado."),
            ScopeCatalog.Create("dhole.notifications.inbox.mark-read", "Notificaciones · Marcar notificación propia como leída", "Permite exclusivamente la acción sobre notificaciones del usuario autenticado."),
            ScopeCatalog.Create("dhole.notifications.inbox.mark-all-read", "Notificaciones · Marcar todas las notificaciones propias como leídas", "Permite exclusivamente la acción sobre notificaciones del usuario autenticado."),
            ScopeCatalog.Create("dhole.notifications.hub.ticket.create", "Notificaciones · Generar ticket SignalR", "Permite exclusivamente la acción indicada; no reemplaza la autorización por recurso."),
            ScopeCatalog.Create("dhole.notifications.hub.negotiate", "Notificaciones · Negociar conexión SignalR", "Permite exclusivamente la acción indicada; no reemplaza la autorización por recurso."),
            ScopeCatalog.Create("dhole.notifications.hub.connect", "Notificaciones · Conectar al transporte SignalR", "Permite exclusivamente la acción indicada; no reemplaza la autorización por recurso."),
            ScopeCatalog.Create("dhole.notifications.hub.subscribe-resource", "Notificaciones · Suscribirse a recurso autorizado", "Permite exclusivamente la acción indicada; no reemplaza la autorización por recurso."),
            ScopeCatalog.Create("dhole.notifications.hub.unsubscribe-resource", "Notificaciones · Cancelar suscripción a recurso", "Permite exclusivamente la acción indicada; no reemplaza la autorización por recurso."),
        ];
}
