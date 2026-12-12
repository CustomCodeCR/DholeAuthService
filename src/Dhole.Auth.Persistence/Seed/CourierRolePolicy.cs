namespace Dhole.Auth.Persistence.Seed;

public static class CourierRolePolicy
{
    public static IReadOnlyDictionary<string, string[]> Grants { get; } = new Dictionary<string, string[]>
    {
        ["Courier Consulta"] = ["galago.courier.lockers.view", "galago.courier.lockers.view-detail", "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf"],
        ["Courier Operativo"] = ["galago.courier.lockers.view", "galago.courier.lockers.view-detail", "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf", "galago.courier.lockers.create", "galago.courier.lockers.lookup-taxpayer", "galago.courier.lockers.edit"],
        ["Courier Supervisor"] = ["galago.courier.lockers.view", "galago.courier.lockers.view-detail", "galago.courier.lockers.subscribe", "galago.courier.lockers.download-pdf", "galago.courier.lockers.create", "galago.courier.lockers.lookup-taxpayer", "galago.courier.lockers.edit", "galago.courier.lockers.notify", "galago.courier.lockers.delete"]
    };
}
