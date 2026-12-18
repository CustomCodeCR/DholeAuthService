using System.Text.Json;
using Dhole.Auth.Api.Endpoints;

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
    public void Glass_preferences_are_optional_bounded_and_typed()
    {
        foreach (var json in new[] { """{"glassEnabled":false,"glassOpacity":0}""", """{"glassEnabled":true,"glassOpacity":100,"liquidBlur":48}""", """{"mode":"light"}""" })
        {
            using var doc = JsonDocument.Parse(json);
            Assert.IsTrue(UserProfileEndpoints.IsValidPatch("theme", doc.RootElement));
        }
        foreach (var json in new[] { """{"glassEnabled":"false"}""", """{"glassOpacity":101}""", """{"glassOpacity":-1}""", """{"glassOpacity":"50"}""" })
        {
            using var doc = JsonDocument.Parse(json);
            Assert.IsFalse(UserProfileEndpoints.IsValidPatch("theme", doc.RootElement));
        }
    }

    [TestMethod]
    public void Reject_active_image_formats_and_emit_only_owner_invalidation()
    {
        Assert.IsNull(UserProfileEndpoints.DetectImageType("<svg onload='alert(1)'/>"u8));
        Assert.AreEqual("image/jpeg", UserProfileEndpoints.DetectImageType(new byte[] {255,216,255,217}));
        var user = Guid.NewGuid();
        var id = Guid.NewGuid();
        using var evt = JsonDocument.Parse(UserProfileEndpoints.SerializeProfileChanged(user, id));
        Assert.AreEqual(user.ToString("D"), evt.RootElement.GetProperty("userId").GetString());
        Assert.AreEqual(id.ToString("D"), evt.RootElement.GetProperty("eventId").GetString());
        Assert.AreEqual(2, evt.RootElement.EnumerateObject().Count());
    }
}
