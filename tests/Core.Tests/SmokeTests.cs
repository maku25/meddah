using System.Reflection;

namespace Core.Tests;


public class SmokeTests
{
    [Fact]
    public void CoreAssembly_CanBeLoaded()
    {
        var assembly = Assembly.Load("Core");

        Assert.Equal("Core", assembly.GetName().Name);
    }
}