using AiDevHelpers.Plugins.Testing;

namespace NotesReport.Smoke;

public static class SmokeTests
{
    [PluginSmokeTest]
    public static async Task Reports(ISmokeContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        await context.CallToolAsync("notes_report");
    }
}
