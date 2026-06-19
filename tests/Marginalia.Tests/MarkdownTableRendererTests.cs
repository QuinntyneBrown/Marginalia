using Marginalia.Rendering;
using Marginalia.Scanning;
using Xunit;

namespace Marginalia.Tests;

public sealed class MarkdownTableRendererTests
{
    private static readonly MarkdownTableRenderer Renderer = new();

    [Fact]
    public void Renders_heading_table_header_and_rows()
    {
        var markdown = Renderer.Render("Acme", [new TypeEntry("Widget", "class", "Acme.Core", "src/Widget.cs")]);

        Assert.StartsWith("# Acme\n", markdown);
        Assert.Contains("| Type | Kind | Namespace | File | Notes |", markdown);
        Assert.Contains("| --- | --- | --- | --- | --- |", markdown);
        Assert.Contains("| `Widget` | class | `Acme.Core` | `src/Widget.cs` |  |", markdown);
    }

    [Fact]
    public void Leaves_the_notes_column_empty()
    {
        var markdown = Renderer.Render("T", [new TypeEntry("A", "class", "N", "A.cs")]);

        var row = markdown.Split('\n').Single(line => line.Contains("`A`"));
        Assert.EndsWith("|  |", row);
    }

    [Fact]
    public void Labels_the_global_namespace()
    {
        var markdown = Renderer.Render("T", [new TypeEntry("Loose", "class", "", "Loose.cs")]);

        Assert.Contains("| `Loose` | class | (global) | `Loose.cs` |  |", markdown);
    }

    [Fact]
    public void Sorts_by_namespace_then_path_then_name()
    {
        var entries = new[]
        {
            new TypeEntry("Zebra", "class", "B", "z.cs"),
            new TypeEntry("Apple", "class", "A", "a.cs"),
            new TypeEntry("Mango", "class", "A", "m.cs"),
        };

        var markdown = Renderer.Render("T", entries);
        var order = markdown.Split('\n')
            .Where(line => line.StartsWith("| `"))
            .Select(line => line)
            .ToList();

        Assert.Equal(3, order.Count);
        Assert.Contains("`Apple`", order[0]);
        Assert.Contains("`Mango`", order[1]);
        Assert.Contains("`Zebra`", order[2]);
    }

    [Fact]
    public void Emits_a_friendly_message_when_no_types_are_found()
    {
        var markdown = Renderer.Render("Empty", []);

        Assert.Equal("# Empty\n\n_No types were found._\n", markdown);
    }

    [Fact]
    public void Trims_the_title()
    {
        var markdown = Renderer.Render("  Spaced  ", []);

        Assert.StartsWith("# Spaced\n", markdown);
    }

    [Fact]
    public void Rejects_a_blank_title()
    {
        Assert.Throws<ArgumentException>(() => Renderer.Render("   ", []));
    }
}
