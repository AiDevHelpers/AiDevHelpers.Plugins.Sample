using AiDevHelpers.Plugins;
using AiDevHelpers.Plugins.Manifest;
using AiDevHelpers.Plugins.Settings;
using Cookbook.Common;

namespace Cookbook.Core;

/// <summary>
/// One plugin per recipe list: a hosted service, a secret setting and a settings page. For a contract, see NotesPlugin
/// (provides one) and NotesReportPlugin (consumes it).
/// </summary>
[McpPlugin("aidevhelpers.cookbook", "Cookbook", "Greets and remembers who was greeted.")]
[PluginData("greetings", DataEntryKind.State, DataRebuild.CreateEmpty)]
[PluginSetting("greeting", SettingKind.Text, "Greeting", "The word a greeting starts with.", Default = "Hello")]
[PluginSetting("apiKey", SettingKind.Secret, "API key", "A secret: kept out of the settings file and never shown.")]
[SettingsPage("general", "Cookbook")]
[SettingsSection("general", "main", "Greeting", "greeting", "apiKey")]
public sealed partial class CookbookPlugin
{
    public void Setup(IPluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var folder = context.DataDirectory;
        var state = new ServiceState();
        context.AddSingleton(_ => new GreetingStore(folder));
        context.AddSingleton(_ => state);
        // Started when the plugin loads and stopped when it unloads.
        context.AddHostedService<Heartbeat>();
        context.AddToolType(typeof(GreetingTools));
    }
}
