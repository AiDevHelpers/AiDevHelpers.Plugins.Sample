using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Packaging.Tests;

/// <summary>The plugin packages' version lives in Directory.Packages.props only; a second copy goes stale.</summary>
public sealed class VersionSourceTests
{
    [Fact]
    public void NoOtherFileHardCodesThePackagesVersion()
    {
        var root = typeof(VersionSourceTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(a => a.Key == "RepoRoot").Value!;
        string[] skipped = ["bin", "obj", "artifacts", "feed", ".git"];

        var copies = Directory.EnumerateFiles(Path.GetFullPath(root), "*", SearchOption.AllDirectories)
            .Where(file => !Path.GetRelativePath(root, file).Split(Path.DirectorySeparatorChar).Any(skipped.Contains))
            .Where(file => Path.GetFileName(file) is not ("Directory.Packages.props" or "ci.yml"))
            .Where(file => Regex.IsMatch(File.ReadAllText(file), @"\b\d+\.\d+\.\d+-alpha"))
            .Select(file => Path.GetRelativePath(root, file));

        Assert.Empty(copies);
    }

    [Fact]
    public void TheWorkflowCallsTheReleaseThePackagesComeFrom()
    {
        var root = typeof(VersionSourceTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(a => a.Key == "RepoRoot").Value!;
        var version = XDocument.Load(Path.Combine(root, "Directory.Packages.props")).Descendants("AiDevHelpersPluginsVersion").Single().Value;
        var workflow = File.ReadAllText(Path.Combine(root, ".github", "workflows", "ci.yml"));

        Assert.Contains($"build-test-pack.yml@v{version}\n", workflow.ReplaceLineEndings("\n"), StringComparison.Ordinal);
        Assert.Contains($"plugins-version: {version}\n", workflow.ReplaceLineEndings("\n"), StringComparison.Ordinal);
    }
}
