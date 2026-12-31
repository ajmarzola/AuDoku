using System.Reflection;

namespace AuDoku.Tests;

public class InfrastructureSmokeTests
{
    [Fact]
    [Trait("Category", "Infrastructure")]
    public void CoreAssembly_CanBeLoaded()
    {
        // Smoke test da infraestrutura, sem regras de negócio.
        var assembly = Assembly.Load(new AssemblyName("AuDoku.Core"));
        Assert.Equal("AuDoku.Core", assembly.GetName().Name);
    }
}
