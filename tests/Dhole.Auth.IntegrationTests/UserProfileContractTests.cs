using System.Text.Json;
using Dhole.Auth.Api.Endpoints;
using Dhole.Auth.Persistence.Messaging;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class UserProfileContractTests
{
    [TestMethod]
    public void Preferences_reject_unknown_sections_keys_and_invalid_types()
    {
        using var valid = JsonDocument.Parse("""{"mode":"dark","liquidBlur":26}""");
        using var invalid = JsonDocument.Parse("""{"role":"SuperUsuario"}""");
        using var invalidRange = JsonDocument.Parse("""{"liquidBlur":99}""");
        Assert.IsTrue(UserProfileEndpoints.IsValidPatch("theme", valid.RootElement));
        Assert.IsFalse(UserProfileEndpoints.IsValidPatch("permissions", valid.RootElement));
        Assert.IsFalse(UserProfileEndpoints.IsValidPatch("theme", invalid.RootElement));
        Assert.IsFalse(UserProfileEndpoints.IsValidPatch("theme", invalidRange.RootElement));
    }

    [TestMethod]
    public void Reject_active_image_formats_and_emit_only_owner_invalidation()
    {
        Assert.IsNull(UserProfileEndpoints.DetectImageType("<svg onload='alert(1)'/>"u8));
        Assert.AreEqual("image/jpeg", UserProfileEndpoints.DetectImageType(new byte[] {255,216,255,217}));
        var user = Guid.NewGuid();
        var id = Guid.NewGuid();
        using var evt = JsonDocument.Parse(AuthRealtimeInvalidation.Serialize(id, user, 1,
            id.ToString("D"), DateTimeOffset.UtcNow, ["profile"]));
        Assert.AreEqual($"auth:user:{user:D}", evt.RootElement.GetProperty("audienceRef").GetString());
        Assert.AreEqual("profile", evt.RootElement.GetProperty("payload").GetProperty("changedFields")[0].GetString());
    }
}
