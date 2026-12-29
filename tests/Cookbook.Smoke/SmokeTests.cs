using AiDevHelpers.Plugins.Testing;

namespace Cookbook.Smoke;

public static class SmokeTests
{
    [PluginSmokeTest(Allow = ["cookbook_greet"])]
    public static async Task GreetsAndLists(ISmokeContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        await context.CallToolAsync("cookbook_greet", new Dictionary<string, object?> { ["name"] = "Sam" });
        await context.CallToolAsync("cookbook_list");
        await context.CallToolAsync("cookbook_status");
    }
}
