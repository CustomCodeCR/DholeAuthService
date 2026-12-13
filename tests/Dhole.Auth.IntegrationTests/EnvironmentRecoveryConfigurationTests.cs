using Dhole.Auth.Api.Endpoints;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Auth.IntegrationTests;

[TestClass]
public sealed class EnvironmentRecoveryConfigurationTests
{
    [TestMethod]
    public void DedicatedCredentialsAndBothDestinationsAreRequired()
    {
        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["STORAGE_HTTP_URL"] = "https://storage.example/",
            ["DATAEXTRACTION_HTTP_URL"] = "https://extraction.example/"
        }).Build();
        var storage = new string('s', 40);
        var extraction = new string('e', 40);
        var shared = new string('o', 40);
        Assert.IsTrue(EnvironmentRecoveryEndpoints.ValidRecoveryConfiguration(cfg, storage, extraction, shared, null));
        Assert.IsFalse(EnvironmentRecoveryEndpoints.ValidRecoveryConfiguration(cfg, null, extraction, shared, null));
        Assert.IsFalse(EnvironmentRecoveryEndpoints.ValidRecoveryConfiguration(cfg, storage, storage, shared, null));
        Assert.IsFalse(EnvironmentRecoveryEndpoints.ValidRecoveryConfiguration(cfg, shared, extraction, shared, null));
        Assert.IsFalse(EnvironmentRecoveryEndpoints.ValidRecoveryConfiguration(cfg, storage, "short", shared, null));
        cfg["DATAEXTRACTION_HTTP_URL"] = "https://user:password@extraction.example/";
        Assert.IsFalse(EnvironmentRecoveryEndpoints.ValidRecoveryConfiguration(cfg, storage, extraction, shared, null));
    }
}
