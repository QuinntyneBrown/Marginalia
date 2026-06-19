using Marginalia.Application;
using Marginalia.Configuration;
using Marginalia.Output;
using Marginalia.Rendering;
using Marginalia.Scanning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace Marginalia.DependencyInjection;

/// <summary>Composition root helpers for wiring Marginalia into a service collection.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Registers logging, options and every Marginalia service.</summary>
    /// <param name="services">The container being built.</param>
    /// <param name="minimumLogLevel">Lowest level emitted to the console.</param>
    public static IServiceCollection AddMarginalia(
        this IServiceCollection services,
        LogLevel minimumLogLevel = LogLevel.Information)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddLogging(builder =>
        {
            builder.SetMinimumLevel(minimumLogLevel);
            builder.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.IncludeScopes = false;
            });
        });

        // Keep diagnostics on stderr so the result line on stdout stays clean and pipe-friendly.
        services.Configure<ConsoleLoggerOptions>(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

        services.AddOptions<ScanOptions>();

        services.AddSingleton<ISourceFileLocator, SourceFileLocator>();
        services.AddSingleton<ITypeExtractor, RoslynTypeExtractor>();
        services.AddSingleton<IMarkdownRenderer, MarkdownTableRenderer>();
        services.AddSingleton<IReportWriter, FileReportWriter>();
        services.AddSingleton<IClipboardService, ClipboardService>();
        services.AddSingleton<IEditorLauncher, VsCodeEditorLauncher>();
        services.AddSingleton<IScanService, ScanService>();

        return services;
    }
}
