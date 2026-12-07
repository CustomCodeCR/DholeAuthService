namespace Dhole.Auth.Domain.Shared;

public static class UserSystemAccess
{
    public const string Claim = "dhole_systems";
    public const string SessionClaim = "dhole_system";
    public const int LegacyMask = 3;
    private static readonly (string Code, int Bit)[] Systems = [("erp", 1), ("courier", 2), ("cloud", 4), ("x4", 8)];
    public static bool TryParse(IReadOnlyCollection<string> codes, out int mask)
    {
        mask = 0;
        foreach (var code in codes)
        {
            var system = Systems.FirstOrDefault(s => s.Code == code);
            if (system.Bit == 0 || (mask & system.Bit) != 0) return false;
            mask |= system.Bit;
        }
        return true;
    }
    public static bool Allows(int mask, string code) => Systems.Any(s => s.Code == code && (mask & s.Bit) != 0);
    public static string[] Codes(int mask) => Systems.Where(s => (mask & s.Bit) != 0).Select(s => s.Code).ToArray();
    public static Dictionary<string, string> Claims(int mask, string sessionSystem) => new()
    {
        [Claim] = string.Join(",", Codes(mask)), [SessionClaim] = sessionSystem
    };
}
