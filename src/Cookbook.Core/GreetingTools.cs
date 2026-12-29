using System.ComponentModel;
using AiDevHelpers.Plugins;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using Cookbook.Common;

namespace Cookbook.Core;

/// <summary>The plugin's tools. Every tool says whether it is safe or dangerous.</summary>
[McpServerToolType]
public sealed class GreetingTools(GreetingStore store, IPluginSettings settings, ServiceState state)
{
    [McpServerTool(Name = "cookbook_status")]
    [Description("Says whether the background service runs and whether the API key is set.")]
    [SafeTool]
    public async Task<string> StatusAsync(CancellationToken cancellationToken)
    {
        var key = await settings.GetSecretAsync("apiKey", cancellationToken).ConfigureAwait(false);
        return $"Background service: {(state.Running ? "running" : "stopped")}. API key: {(key is null ? "not set" : "set")}.";
    }

    [McpServerTool(Name = "cookbook_list")]
    [Description("Lists who was greeted, oldest first.")]
    [SafeTool]
    public string List() => string.Join('\n', store.All());

    [McpServerTool(Name = "cookbook_greet")]
    [Description("Greets someone and remembers the name.")]
    [DangerousTool(DangerLevel.Low)]
    public string Greet([Description("Who to greet.")] string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new McpException(Strings.Get("EmptyName"));
        }

        store.Add(name);
        return string.Format(System.Globalization.CultureInfo.CurrentCulture, Strings.Get("Greeting"), settings.Get<string>("greeting"), name);
    }
}
