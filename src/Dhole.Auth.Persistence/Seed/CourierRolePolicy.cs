namespace Dhole.Auth.Persistence.Seed;
public static class CourierRolePolicy
{
    public static IReadOnlyDictionary<string, string[]> Grants { get; } = new Dictionary<string, string[]>
    {
        ["Courier Consulta"] = ["courier.miami-locker.read"],
        ["Courier Operativo"] = ["courier.miami-locker.read", "courier.miami-locker.create", "courier.miami-locker.update"],
        ["Courier Supervisor"] = ["courier.miami-locker.read", "courier.miami-locker.create", "courier.miami-locker.update", "courier.miami-locker.notify", "courier.miami-locker.delete"]
    };
}
