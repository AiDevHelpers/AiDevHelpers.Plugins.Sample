using System.Reflection;
using AiDevHelpers.Plugins.Testing;
using ModelContextProtocol.Protocol;
using Cookbook.Core;

namespace Cookbook.Tests;

public sealed class CookbookTests
{
    private static string Manifest => typeof(CookbookTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == "Manifest").Value!;

    private static string Text(CallToolResult result) => string.Concat(result.Content.OfType<TextContentBlock>().Select(c => c.Text));

    private static Dictionary<string, object?> Name(string name) => new() { ["name"] = name };

    [Fact]
    public async Task SomeoneGreetedIsListed()
    {
        await using var host = await PluginTestHost.StartAsync(new CookbookPlugin(), Manifest);

        await host.CallToolAsync("cookbook_greet", Name("Sam"));

        Assert.Contains("Sam", Text(await host.CallToolAsync("cookbook_list")));
    }

    [Fact]
    public async Task TheGreetingWordComesFromTheSetting()
    {
        await using var host = await PluginTestHost.StartAsync(new CookbookPlugin(), Manifest, new FakeSettings().Set("greeting", "Howdy"));

        Assert.StartsWith("Howdy", Text(await host.CallToolAsync("cookbook_greet", Name("Sam"))), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheSecretIsReportedButNeverShown()
    {
        await using var host = await PluginTestHost.StartAsync(new CookbookPlugin(), Manifest, new FakeSettings().SetSecret("apiKey", "s3cret-value"));

        var answer = Text(await host.CallToolAsync("cookbook_status"));

        Assert.Contains("API key: set", answer, StringComparison.Ordinal);
        Assert.DoesNotContain("s3cret-value", answer, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheHostedServiceRunsWhileThePluginIsLoaded()
    {
        await using var host = await PluginTestHost.StartAsync(new CookbookPlugin(), Manifest);

        Assert.Contains("Background service: running", Text(await host.CallToolAsync("cookbook_status")), StringComparison.Ordinal);
    }

    [Fact]
    public void TheSettingsPageListsBothSettings()
    {
        var manifest = File.ReadAllText(Manifest);

        Assert.Contains("greeting", manifest, StringComparison.Ordinal);
        Assert.Contains("apiKey", manifest, StringComparison.Ordinal);
        var page = Assert.Single(new CookbookPlugin().GetPages());
        Assert.Equal("general", page.Id);
    }

    [Fact]
    public async Task ADeletedDataFolderIsMadeAgain()
    {
        await using var host = await PluginTestHost.StartAsync(new CookbookPlugin(), Manifest);
        await host.CallToolAsync("cookbook_greet", Name("Sam"));

        Directory.Delete(host.DataDirectory, recursive: true);

        Assert.False((await host.CallToolAsync("cookbook_greet", Name("Alex"))).IsError ?? false);
        Assert.Contains("Alex", Text(await host.CallToolAsync("cookbook_list")));
    }
}
