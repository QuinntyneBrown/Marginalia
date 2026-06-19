using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Marginalia.Scanning;

/// <summary>
/// Extracts type declarations from C# source using the Roslyn syntax model.
/// Operates purely on text, so it never touches the file system and is trivially testable.
/// </summary>
public sealed class RoslynTypeExtractor : ITypeExtractor
{
    public IReadOnlyList<TypeEntry> Extract(string sourceText, string displayPath)
    {
        ArgumentNullException.ThrowIfNull(sourceText);
        ArgumentNullException.ThrowIfNull(displayPath);

        var root = CSharpSyntaxTree.ParseText(sourceText).GetRoot();
        var entries = new List<TypeEntry>();

        foreach (var node in root.DescendantNodes())
        {
            var kind = KindOf(node);
            if (kind is null)
            {
                continue;
            }

            entries.Add(new TypeEntry(
                Name: BuildQualifiedName(node),
                Kind: kind,
                Namespace: ResolveNamespace(node),
                RelativePath: displayPath));
        }

        return entries;
    }

    private static string? KindOf(Microsoft.CodeAnalysis.SyntaxNode node) => node switch
    {
        // RecordDeclarationSyntax derives from TypeDeclarationSyntax, so it must be matched first.
        RecordDeclarationSyntax record =>
            record.ClassOrStructKeyword.Text == "struct" ? "record struct" : "record",
        ClassDeclarationSyntax => "class",
        StructDeclarationSyntax => "struct",
        InterfaceDeclarationSyntax => "interface",
        EnumDeclarationSyntax => "enum",
        DelegateDeclarationSyntax => "delegate",
        _ => null,
    };

    private static string BuildQualifiedName(Microsoft.CodeAnalysis.SyntaxNode node)
    {
        var segments = new Stack<string>();
        segments.Push(SimpleName(node));

        foreach (var ancestor in node.Ancestors())
        {
            if (ancestor is TypeDeclarationSyntax containingType)
            {
                segments.Push(containingType.Identifier.Text + TypeParametersOf(containingType));
            }
        }

        return string.Join('.', segments);
    }

    private static string SimpleName(Microsoft.CodeAnalysis.SyntaxNode node) => node switch
    {
        TypeDeclarationSyntax type => type.Identifier.Text + TypeParametersOf(type),
        EnumDeclarationSyntax @enum => @enum.Identifier.Text,
        DelegateDeclarationSyntax @delegate => @delegate.Identifier.Text + (@delegate.TypeParameterList?.ToString() ?? string.Empty),
        _ => string.Empty,
    };

    private static string TypeParametersOf(TypeDeclarationSyntax type) =>
        type.TypeParameterList?.ToString() ?? string.Empty;

    private static string ResolveNamespace(Microsoft.CodeAnalysis.SyntaxNode node)
    {
        var segments = new Stack<string>();
        foreach (var ancestor in node.Ancestors())
        {
            if (ancestor is BaseNamespaceDeclarationSyntax @namespace)
            {
                segments.Push(@namespace.Name.ToString());
            }
        }

        return string.Join('.', segments);
    }
}
