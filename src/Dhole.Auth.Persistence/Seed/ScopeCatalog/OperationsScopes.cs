namespace Dhole.Auth.Persistence.Seed;

// Scope definitions are synchronized on Auth startup. Memberships are always assigned explicitly.
internal static class OperationsScopes
{
    public const string TeamManage = "operations.team.manage";
    public const string ConsolidationItineraryRead = "operations.consolidation-itinerary.read";
    public const string ConsolidationItineraryManage = "operations.consolidation-itinerary.manage";
    public const string CaseRead = "operations.case.read";
    public const string CaseReadAll = "operations.case.read-all";
    public const string AuditRead = "operations.audit.read";
    public const string ApertureAssign = "operations.aperture.validation.assign";
    public const string ApertureReview = "operations.aperture.validation.review";
    public const string RealtimeRead = "operations.realtime.read";
    public const string OriginRead = "operations.origin.read";
    public const string OriginDepartureConfirm = "operations.origin.departure.confirm";

    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create("operations.case.create", "Operaciones · Crear Trámites", "Permite abrir expedientes IDTRA autorizados."),
        ScopeCatalog.Create(CaseRead, "Operaciones · Ver Trámites", "Consulta expedientes donde el usuario participa o está asignado."),
        ScopeCatalog.Create(CaseReadAll, "Operaciones · Trámites · Consultar todos", "Consulta transversal de expedientes; requiere también operations.case.read."),
        ScopeCatalog.Create(TeamManage, "Operaciones · Equipos · Administrar integrantes", "Permite configurar equipos y asignar empleados activos desde Auth. Sincroniza los scopes operativos derivados de la membresía sin modificar permisos directos."),
        ScopeCatalog.Create("operations.assignment.manage", "Operaciones · Asignaciones · Administrar", "Gestiona la asignación de etapas y responsables autorizados."),
        ScopeCatalog.Create(ApertureAssign, "Operaciones · Aperturas · Asignar dos validadores", "Selecciona dos revisores diferentes del pool activo."),
        ScopeCatalog.Create(ApertureReview, "Operaciones · Verificar Aperturas", "Permite emitir una decisión individual sobre la validación asignada."),
        ScopeCatalog.Create("operations.document.manage", "Operaciones · Documentación", "Registra y gestiona versiones de documentos de expedientes autorizados."),
        ScopeCatalog.Create("operations.document.upload", "Operaciones · Documentación · Cargar", "Carga y registra documentos operativos dentro de una etapa asignada y autorizada."),
        ScopeCatalog.Create("operations.document.edit", "Operaciones · Documentación · Modificar", "Permiso de acción para modificar documentos propios, sujeto a política de etapa."),
        ScopeCatalog.Create("operations.document.validate", "Operaciones · Documentación · Validar", "Permiso de acción para validar documentos propios, sujeto a política de etapa."),
        ScopeCatalog.Create("operations.document.delete", "Operaciones · Documentación · Eliminar", "Permiso de acción explícito; sujeto a retención y autorización del recurso."),
        ScopeCatalog.Create("operations.case.update", "Operaciones · Modificar Trámites", "Edita los datos de apertura de expedientes autorizados."),
        ScopeCatalog.Create("operations.aperture.update", "Operaciones · Aperturas · Actualizar", "Autoriza acciones operativas de actualización de apertura sujetas a acceso al expediente."),
        ScopeCatalog.Create("operations.origin.update", "Operaciones · Coordinación Origen", "Actualiza hitos, planificación y peso real de expedientes asignados."),
        ScopeCatalog.Create("operations.cost.validate", "Operaciones · Costos · Validar", "Registra conciliación del rubro de la QUO únicamente en la etapa y equipo autorizados."),
        ScopeCatalog.Create("operations.cost.read", "Operaciones · Costos · Consultar", "Consulta costos del expediente autorizado sin autorizar ventas o márgenes."),
        ScopeCatalog.Create("operations.finance.manage", "Operaciones · Finanzas · Consultar información comercial", "Autoriza datos de venta y condiciones comerciales en expedientes autorizados."),
        ScopeCatalog.Create("operations.closure.operational.approve", "Operaciones · Cierre · Aprobación operativa", "Requiere jefatura operativa activa y evidencia del expediente."),
        ScopeCatalog.Create("operations.closure.financial.approve", "Operaciones · Cierre · Aprobación financiera", "Requiere jefatura financiera activa y validación independiente."),
        ScopeCatalog.Create("operations.origin.read-all", "Operaciones · Coordinación origen · Consultar todos", "Consulta transversal de expedientes en coordinación origen, sujeta a membresía de supervisión activa."),
        ScopeCatalog.Create(OriginRead, "Operaciones · Coordinación origen · Consultar", "Permite consultar el avance de origen de expedientes autorizados."),
        ScopeCatalog.Create(OriginDepartureConfirm, "Operaciones · Coordinación origen · Confirmar salida", "Permite confirmar hitos de salida según las reglas operativas."),
        ScopeCatalog.Create("operations.workflow.transfer", "Operaciones · Flujo · Transferir expediente", "Ejecuta una transferencia manual autorizada según la regla vigente y la asignación efectiva."),
        ScopeCatalog.Create("operations.internal-note.read", "Operaciones · Notas internas · Consultar", "Consulta las notas internas de expedientes autorizados."),
        ScopeCatalog.Create("operations.internal-note.create", "Operaciones · Notas internas · Crear", "Agrega notas internas con trazabilidad de autor."),
        ScopeCatalog.Create("operations.carrier.connection.read", "Operaciones · Navieras · Consultar integraciones", "Consulta el catálogo de conexiones marítimas."),
        ScopeCatalog.Create("operations.carrier.connection.manage", "Operaciones · Navieras · Administrar integraciones", "Administra capacidades y conexiones autorizadas."),
        ScopeCatalog.Create(AuditRead, "Operaciones · Auditoría · Consultar", "Permite consultar eventos auditados de equipos y expedientes; no autoriza modificaciones."),
        ScopeCatalog.Create("operations.case.delete", "Operaciones · Eliminar Trámites", "Permiso para eliminación autorizada de trámites."),
        ScopeCatalog.Create("operations.transit.manage", "Operaciones · Tránsito", "Trabajo de tránsito del equipo asignado."),
        ScopeCatalog.Create("operations.transit.read", "Operaciones · Tránsito · Consultar", "Consulta etapas de tránsito autorizadas sin conceder modificación."),
        ScopeCatalog.Create("operations.destination.read", "Operaciones · Destino · Consultar", "Consulta destinos autorizados; requiere también alcance de país y acceso al expediente."),
        ScopeCatalog.Create("operations.destination.update", "Operaciones · Destino · Ejecutar etapa", "Requiere alcance de país, tramo confirmado y asignación efectiva; no concede acceso a otros países."),
        ScopeCatalog.Create("operations.inventory.read", "Operaciones · Inventario regional · Consultar", "Consulta existencias, movimientos y conciliaciones de la empresa. Requiere operations.case.read; no concede permisos de destino."),
        ScopeCatalog.Create("operations.inventory.write", "Operaciones · Inventario regional · Registrar", "Registra mercancía, ingresos, salidas y conteos físicos documentados; requiere operations.inventory.read."),
        ScopeCatalog.Create("operations.inventory.reconcile", "Operaciones · Inventario regional · Conciliar", "Autoriza una conciliación independiente y el ajuste documentado; no concede permisos sobre trámites de Panamá o Costa Rica."),
        ScopeCatalog.Create("operations.destination.regional-cr", "Operaciones · Regional · Costa Rica parcial", "Solo recolecciones y exportaciones aduanales terrestres contratadas hacia Regional; requiere permiso de acción y asignación. No autoriza importación, entrega, almacenaje, impuestos ni destino Panamá."),
        ScopeCatalog.Create("operations.destination.cr", "Operaciones · Destino · Alcance Costa Rica", "Limita el alcance de país a Costa Rica; no autoriza acciones por sí solo."),
        ScopeCatalog.Create("operations.destination.pa", "Operaciones · Destino · Alcance Panamá", "Limita el alcance de país a Panamá; no autoriza acciones por sí solo."),
        ScopeCatalog.Create("operations.destination.ni", "Operaciones · Destino · Alcance Nicaragua", "Limita el alcance de país a Nicaragua; no autoriza acciones por sí solo."),
        ScopeCatalog.Create("operations.destination.hn", "Operaciones · Destino · Alcance Honduras", "Limita el alcance de país a Honduras; no autoriza acciones por sí solo."),
        ScopeCatalog.Create("operations.destination.sv", "Operaciones · Destino · Alcance El Salvador", "Limita el alcance de país a El Salvador; no autoriza acciones por sí solo."),
        ScopeCatalog.Create("operations.destination.gt", "Operaciones · Destino · Alcance Guatemala", "Limita el alcance de país a Guatemala; no autoriza acciones por sí solo."),
        ScopeCatalog.Create("operations.destination.co", "Operaciones · Destino · Alcance Colombia", "Alcance de país; exige acceso al expediente y permiso de acción."),
        ScopeCatalog.Create("operations.destination.cw", "Operaciones · Destino · Alcance Curazao", "Alcance de país; exige acceso al expediente y permiso de acción."),
        ScopeCatalog.Create(ConsolidationItineraryRead, "Operaciones · Itinerarios de consolidados · Consultar", "Consulta itinerarios compartidos y únicamente los trámites autorizados por su alcance operativo."),
        ScopeCatalog.Create(ConsolidationItineraryManage, "Operaciones · Itinerarios de consolidados · Gestionar", "Crea itinerarios y actualiza fechas planificadas de consolidados autorizados; no concede acceso a tarifas ni a trámites fuera de alcance."),
        ScopeCatalog.Create("operations.itinerary.configure", "Operaciones · Itinerario · Configurar", "Prepara tramos de expedientes autorizados con ubicaciones verificadas y responsabilidad explícita."),
        ScopeCatalog.Create("operations.transit.update", "Operaciones · Tránsito · Actualizar", "Actualiza planificación del tramo propio; no concede transferencia ni confirmación de salida real."),
        ScopeCatalog.Create("operations.destination.us", "Operaciones · Destino · Alcance Estados Unidos", "Alcance de país; requiere permiso de acción y responsabilidad sobre el destino."),
        ScopeCatalog.Create("operations.destination.all", "Operaciones · Destino · Alcance todos los países", "Alcance explícito de países; exige también permiso de acción y acceso al expediente."),
        ScopeCatalog.Create("operations.central-america.manage", "Operaciones · Centroamérica", "Trabajo del equipo de Centroamérica."),
        ScopeCatalog.Create("operations.land.manage", "Operaciones · Terrestres", "Trabajo de equipos terrestres."),
        ScopeCatalog.Create("operations.costa-rica.manage", "Operaciones · Costa Rica", "Trabajo del equipo Costa Rica."),
        ScopeCatalog.Create("operations.panama.manage", "Operaciones · Panamá", "Trabajo del equipo Panamá."),
        ScopeCatalog.Create("operations.team.read", "Operaciones · Ver Equipos", "Consulta de equipos de la empresa."),
        ScopeCatalog.Create("operations.team.member.assign", "Operaciones · Asignar usuarios a equipos", "Asignación de integrantes elegibles de la empresa."),
        ScopeCatalog.Create("operations.team.member.remove", "Operaciones · Remover usuarios de equipos", "Retiro de integrantes sujeto a auditoría."),
        ScopeCatalog.Create("operations.pricing.quote.read", "Operaciones · Cotizaciones · Consultar QUO aceptadas", "Consulta datos logísticos de QUO aceptadas para IDTRA; no concede acceso al módulo Pricing ni a importes."),
        ScopeCatalog.Create("operations.pricing.quote.link", "Operaciones · Cotizaciones · Vincular QUO a IDTRA", "Autoriza registrar el vínculo en expedientes visibles y compatibles; no permite editar tarifas comerciales."),
        ScopeCatalog.Create("operations.crm.account.select", "Operaciones · Aperturas · Seleccionar cuentas CRM", "Consulta únicamente identidad de cuentas activas y responsable comercial para aperturas."),
        ScopeCatalog.Create("operations.crm.contact.read", "Operaciones · Aperturas · Consultar contactos logísticos", "Consulta únicamente contactos activos habilitados para operaciones de una cuenta."),
        ScopeCatalog.Create("operations.catalog.cabys.read", "Operaciones · Aperturas · Consultar CABYS", "Consulta el catálogo CABYS sin acceso al módulo Pricing."),
        ScopeCatalog.Create("dhole.operations.cases.view-contacts", "Operaciones · Consultar contactos", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.cases.view-detail", "Operaciones · Consultar detalle", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.cases.view-extraction-jobs", "Operaciones · Consultar extracciones", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.dashboard.view", "Operaciones · Consultar dashboard", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.cases.view-tabs", "Operaciones · Consultar pestañas", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.cases.view-tabs-v2", "Operaciones · Consultar navegación V2", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.cases.view-workspace", "Operaciones · Consultar workspace", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.apertures.view-completeness", "Operaciones · Consultar completitud", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.apertures.view-draft", "Operaciones · Consultar borrador de expediente", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.apertures.view-create-context", "Operaciones · Consultar contexto de apertura", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.aperture-drafts.view", "Operaciones · Consultar borrador propio", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.aperture-drafts.save", "Operaciones · Guardar borrador propio", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.aperture-drafts.delete", "Operaciones · Eliminar borrador propio", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.costs.view", "Operaciones · Consultar costos", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.costs.view-origin", "Operaciones · Consultar costos de origen", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.origin.confirm-weight", "Operaciones · Confirmar peso real", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.origin.edit-planning", "Operaciones · Actualizar planificación", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.origin.edit-progress", "Operaciones · Actualizar avance", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.origin.view-profile", "Operaciones · Consultar perfil de origen", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create("dhole.operations.origin.view-transition-checklist", "Operaciones · Consultar checklist de transición", "Autoriza la acción indicada; conserva los controles de acceso al expediente, empresa y equipo."),
        ScopeCatalog.Create(RealtimeRead, "Operaciones · Tiempo real · Suscribirse", "Autoriza acceso a notificaciones SignalR de expedientes visibles para el usuario.")
    ];
}
