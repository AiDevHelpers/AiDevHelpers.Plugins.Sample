using AiDevHelpers.Plugins.Testing;

namespace Notes.Smoke;

public static class SmokeTests
{
    [PluginSmokeTest(Allow = ["notes_add"])]
    public static async Task AddsAndLists(ISmokeContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        await context.CallToolAsync("notes_add", new Dictionary<string, object?> { ["text"] = "milk" });
        await context.CallToolAsync("notes_list");
    }
}
