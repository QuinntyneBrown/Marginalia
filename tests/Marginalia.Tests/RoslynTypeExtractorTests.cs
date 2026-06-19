using Marginalia.Scanning;
using Xunit;

namespace Marginalia.Tests;

public sealed class RoslynTypeExtractorTests
{
    private static readonly RoslynTypeExtractor Extractor = new();

    private static IReadOnlyList<TypeEntry> Extract(string source) => Extractor.Extract(source, "Sample.cs");

    [Theory]
    [InlineData("public class Widget {}", "Widget", "class")]
    [InlineData("public interface IWidget {}", "IWidget", "interface")]
    [InlineData("public enum Color { Red }", "Color", "enum")]
    [InlineData("public struct Point { public int X; }", "Point", "struct")]
    [InlineData("public record Person(string Name);", "Person", "record")]
    [InlineData("public record struct Money(decimal Amount);", "Money", "record struct")]
    [InlineData("public delegate void Notify(int value);", "Notify", "delegate")]
    public void Identifies_each_declaration_kind(string source, string expectedName, string expectedKind)
    {
        var entry = Assert.Single(Extract(source));

        Assert.Equal(expectedName, entry.Name);
        Assert.Equal(expectedKind, entry.Kind);
    }

    [Fact]
    public void Captures_file_scoped_namespace()
    {
        var entry = Assert.Single(Extract("namespace Acme.Billing; public class Invoice {}"));

        Assert.Equal("Acme.Billing", entry.Namespace);
        Assert.Equal("Invoice", entry.Name);
    }

    [Fact]
    public void Captures_block_namespace()
    {
        var entry = Assert.Single(Extract("namespace Acme.Web { public class Controller {} }"));

        Assert.Equal("Acme.Web", entry.Namespace);
    }

    [Fact]
    public void Joins_nested_namespaces()
    {
        var entry = Assert.Single(Extract("namespace Outer { namespace Inner { public class Leaf {} } }"));

        Assert.Equal("Outer.Inner", entry.Namespace);
    }

    [Fact]
    public void Uses_empty_namespace_for_global_declarations()
    {
        var entry = Assert.Single(Extract("public class Loose {}"));

        Assert.Equal(string.Empty, entry.Namespace);
    }

    [Fact]
    public void Qualifies_nested_type_names()
    {
        var entries = Extract("namespace N; public class Outer { public class Inner {} public enum Mode { On } }");

        Assert.Contains(entries, e => e is { Name: "Outer", Kind: "class" });
        Assert.Contains(entries, e => e is { Name: "Outer.Inner", Kind: "class" });
        Assert.Contains(entries, e => e is { Name: "Outer.Mode", Kind: "enum" });
        Assert.All(entries, e => Assert.Equal("N", e.Namespace));
    }

    [Fact]
    public void Includes_generic_type_parameters_in_name()
    {
        var entry = Assert.Single(Extract("namespace N; public class Repository<TEntity, TKey> {}"));

        Assert.Equal("Repository<TEntity, TKey>", entry.Name);
    }

    [Fact]
    public void Records_the_display_path()
    {
        var entries = Extractor.Extract("public class Anything {}", "src/Domain/Anything.cs");

        Assert.Equal("src/Domain/Anything.cs", Assert.Single(entries).RelativePath);
    }

    [Fact]
    public void Returns_nothing_for_a_file_without_types()
    {
        Assert.Empty(Extract("// just a comment\nSystem.Console.WriteLine(\"hi\");"));
    }
}
