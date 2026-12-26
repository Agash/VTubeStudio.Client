using Microsoft.Extensions.DependencyInjection;
using VTubeStudio.Client.DependencyInjection;

namespace VTubeStudio.Client.Tests;

[TestClass]
public sealed class DependencyInjectionTests
{
    [TestMethod]
    public async Task AddVTubeStudioClient_Twice_GivesOneClientAsync()
    {
        await using ServiceProvider services = new ServiceCollection()
            .AddVTubeStudioClient(options => options.PluginName = "My Plugin")
            .AddVTubeStudioClient(options => options.PluginDeveloper = "Someone")
            .BuildServiceProvider();

        Assert.AreSame(
            services.GetRequiredService<VTubeStudioClient>(),
            services.GetRequiredService<VTubeStudioClient>()
        );
    }
}
