using System.Reflection;
using System.Text.RegularExpressions;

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
            .Where(file => Path.GetFileName(file) != "Directory.Packages.props")
            .Where(file => Regex.IsMatch(File.ReadAllText(file), @"\b\d+\.\d+\.\d+-alpha"))
            .Select(file => Path.GetRelativePath(root, file));

        Assert.Empty(copies);
    }
}
