namespace Dhole.Auth.Persistence.Seed;

internal static class SrmScopes
{
    public static IReadOnlyCollection<ScopeSeedDefinition> All =>
    [
        ScopeCatalog.Create("dhole.config.srm.supplier-types.view", "SRM · Tipos de proveedor · Consultar", "Consulta el catálogo especializado de tipos de proveedor."),
        ScopeCatalog.Create("dhole.config.srm.legacy-partners.view", "SRM · Socios anteriores · Consultar", "Consulta los directorios anteriores para importación."),
        ScopeCatalog.Create("dhole.config.srm.legacy-partners.import", "SRM · Socios anteriores · Importar", "Importa un socio anterior al directorio SRM sin modificar su origen."),
        ScopeCatalog.Create("dhole.config.srm.hacienda.lookup", "SRM · Hacienda · Consultar", "Consulta datos fiscales de proveedores de Costa Rica."),
        ScopeCatalog.Create("dhole.config.srm.supplier-followups.view", "SRM · Proveedores · Bitácora · Consultar", "Autoriza exclusivamente la acción indicada sobre proveedores."),
        ScopeCatalog.Create("dhole.config.srm.supplier-followups.create", "SRM · Proveedores · Bitácora · Registrar", "Autoriza exclusivamente la acción indicada sobre proveedores."),
        ScopeCatalog.Create("dhole.config.srm.supplier-routes.view", "SRM · Proveedores · Rutas · Consultar", "Autoriza exclusivamente la acción indicada sobre proveedores."),
        ScopeCatalog.Create("dhole.config.srm.supplier-routes.create", "SRM · Proveedores · Rutas · Crear", "Autoriza exclusivamente la acción indicada sobre proveedores."),
        ScopeCatalog.Create("dhole.config.srm.supplier-routes.edit", "SRM · Proveedores · Rutas · Editar", "Autoriza exclusivamente la acción indicada sobre proveedores."),
        ScopeCatalog.Create("dhole.config.srm.supplier-routes.delete", "SRM · Proveedores · Rutas · Eliminar", "Autoriza exclusivamente la acción indicada sobre proveedores."),
        ScopeCatalog.Create("dhole.config.srm.suppliers.view", "SRM · Proveedores · Consultar", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.suppliers.create", "SRM · Proveedores · Crear", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.suppliers.edit", "SRM · Proveedores · Editar", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.suppliers.delete", "SRM · Proveedores · Archivar", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.supplier-bank-accounts.view", "SRM · Cuentas bancarias · Consultar", "Acceso sensible; no se concede por permisos generales de proveedores."),
        ScopeCatalog.Create("dhole.config.srm.supplier-bank-accounts.edit", "SRM · Cuentas bancarias · Reemplazar", "Acceso sensible; no se concede por permisos generales de proveedores."),
        ScopeCatalog.Create("dhole.config.srm.evaluations.view", "SRM · Evaluaciones · Consultar", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.evaluations.create", "SRM · Evaluaciones · Crear", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.contracts.view", "SRM · Contratos · Consultar", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.contracts.create", "SRM · Contratos · Crear", "Autoriza exclusivamente la acción indicada."),
        ScopeCatalog.Create("dhole.config.srm.pricing-suppliers.view", "SRM · Pricing · Consultar proveedores de pago", "Consulta únicamente identidades de proveedores activos para Pricing."),
        ScopeCatalog.Create("dhole.config.srm.pricing-supplier-coverage.view", "SRM · Pricing · Consultar cobertura de proveedores", "Consulta cobertura logística mínima para Pricing."),
        ScopeCatalog.Create("dhole.config.srm.operations-road-supplier-coverage.view", "SRM · Operaciones · Consultar transportistas terrestres", "Consulta transportistas activos y cobertura mínima para coordinación de origen."),
        ScopeCatalog.Create("srm.supplier.read", "SRM · Proveedores · Consultar", "Permiso específico de SRM: srm.supplier.read."),
        ScopeCatalog.Create("srm.supplier.create", "SRM · Proveedores · Crear", "Permiso específico de SRM: srm.supplier.create."),
        ScopeCatalog.Create("srm.supplier.update", "SRM · Proveedores · Editar", "Permiso específico de SRM: srm.supplier.update."),
        ScopeCatalog.Create("srm.supplier.bank.read", "SRM · Proveedores · Ver cuentas bancarias", "Acceso sensible a cuentas bancarias de proveedores."),
        ScopeCatalog.Create("srm.supplier.bank.manage", "SRM · Proveedores · Administrar cuentas bancarias", "Crear y actualizar cuentas bancarias de proveedores; acceso sensible."),
        ScopeCatalog.Create("srm.supplier.archive", "SRM · Proveedores · Archivar", "Permiso específico de SRM: srm.supplier.archive."),
        ScopeCatalog.Create("srm.performance.read", "SRM · Evaluaciones · Consultar", "Permiso específico de SRM: srm.performance.read."),
        ScopeCatalog.Create("srm.performance.manage", "SRM · Evaluaciones · Administrar", "Permiso específico de SRM: srm.performance.manage."),
        ScopeCatalog.Create("srm.contract.read", "SRM · Contratos · Consultar", "Permiso específico de SRM: srm.contract.read."),
        ScopeCatalog.Create("srm.contract.manage", "SRM · Contratos · Administrar", "Permiso específico de SRM: srm.contract.manage."),
    ];
}
