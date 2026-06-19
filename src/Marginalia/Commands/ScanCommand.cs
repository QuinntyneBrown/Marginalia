using System.CommandLine;
using Marginalia.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Marginalia.Commands;

/// <summary>
/// The root command. It defines the surface (arguments and options) and binds it to
/// <see cref="IScanService"/>. The service container is built per invocation from the
/// parsed options, so the parsed <c>--verbose</c> value is the single source of truth for
/// the log level.
/// </summary>
internal sealed class ScanCommand : RootCommand
{
    public ScanCommand(Func<LogLevel, ServiceProvider> providerFactory)
        : base("Scans a .NET codebase and writes a Markdown inventory of its types, ready for refactoring notes.")
    {
        ArgumentNullException.ThrowIfNull(providerFactory);

        var pathArgument = new Argument<string>("path")
        {
            Description = "Directory to scan, or a file whose containing folder is scanned. Defaults to the current directory.",
            DefaultValueFactory = _ => ".",
        };

        var outputOption = new Option<string?>("--output", "-o")
        {
            Description = "Where to write the Markdown file. Defaults to ./code-inventory.md.",
        };

        var titleOption = new Option<string?>("--title", "-t")
        {
            Description = "Heading for the document. Defaults to the solution, project, or folder name.",
        };

        var noClipboardOption = new Option<bool>("--no-clipboard")
        {
            Description = "Do not copy the generated Markdown to the clipboard.",
        };

        var noOpenOption = new Option<bool>("--no-open")
        {
            Description = "Do not open the generated file in VS Code.",
        };

        var verboseOption = new Option<bool>("--verbose", "-v")
        {
            Description = "Show detailed diagnostic logging.",
        };

        Add(pathArgument);
        Add(outputOption);
        Add(titleOption);
        Add(noClipboardOption);
        Add(noOpenOption);
        Add(verboseOption);

        SetAction(async (parseResult, cancellationToken) =>
        {
            var logLevel = parseResult.GetValue(verboseOption) ? LogLevel.Debug : LogLevel.Warning;
            await using var provider = providerFactory(logLevel);
            var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("Marginalia");

            var request = new ScanRequest(
                Path: parseResult.GetValue(pathArgument)!,
                OutputPath: parseResult.GetValue(outputOption),
                Title: parseResult.GetValue(titleOption),
                CopyToClipboard: !parseResult.GetValue(noClipboardOption),
                OpenInEditor: !parseResult.GetValue(noOpenOption));

            try
            {
                var scanService = provider.GetRequiredService<IScanService>();
                var result = await scanService.RunAsync(request, cancellationToken).ConfigureAwait(false);

                Console.Out.WriteLine(
                    $"Catalogued {result.TypeCount} type(s) from {result.FileCount} file(s) -> {result.OutputPath}");
                return 0;
            }
            catch (DirectoryNotFoundException exception)
            {
                logger.LogError("{Message}", exception.Message);
                return 1;
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning("Scan cancelled.");
                return 130;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Scan failed.");
                return 1;
            }
        });
    }
}
