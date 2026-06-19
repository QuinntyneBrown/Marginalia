using Marginalia.Configuration;
using Marginalia.Scanning;
using Microsoft.Extensions.Options;
using Xunit;

namespace Marginalia.Tests;

public sealed class SourceFileLocatorTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "marginalia-tests-" + Guid.NewGuid().ToString("N"));

    private static SourceFileLocator CreateLocator() => new(Options.Create(new ScanOptions()));

    private void WriteFile(params string[] segments)
    {
        var path = Path.Combine([_root, .. segments]);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "// test");
    }

    [Fact]
    public void Finds_source_files_recursively()
    {
        WriteFile("Root.cs");
        WriteFile("Feature", "Service.cs");

        var files = CreateLocator().Locate(_root);

        Assert.Equal(2, files.Count);
        Assert.Contains(files, f => f.EndsWith("Root.cs", StringComparison.Ordinal));
        Assert.Contains(files, f => f.EndsWith("Service.cs", StringComparison.Ordinal));
    }

    [Fact]
    public void Skips_excluded_directories()
    {
        WriteFile("Keep.cs");
        WriteFile("bin", "Ignored.cs");
        WriteFile("obj", "Debug", "Ignored.cs");
        WriteFile(".git", "Ignored.cs");

        var files = CreateLocator().Locate(_root);

        Assert.Equal(Assert.Single(files), files.Single(f => f.EndsWith("Keep.cs", StringComparison.Ordinal)));
    }

    [Fact]
    public void Skips_generated_files()
    {
        WriteFile("Real.cs");
        WriteFile("Model.g.cs");
        WriteFile("Form.Designer.cs");

        var files = CreateLocator().Locate(_root);

        Assert.Equal("Real.cs", Path.GetFileName(Assert.Single(files)));
    }

    [Fact]
    public void Returns_results_in_a_stable_order()
    {
        WriteFile("c.cs");
        WriteFile("a.cs");
        WriteFile("b.cs");

        var files = CreateLocator().Locate(_root);
        var sorted = files.OrderBy(f => f, StringComparer.Ordinal).ToList();

        Assert.Equal(sorted, files);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
