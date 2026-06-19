using System.CommandLine;
using Marginalia.Commands;
using Marginalia.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// The command builds its container per invocation from the parsed options (so --verbose drives
// the log level). Program just supplies the factory, parses, and invokes.
var command = new ScanCommand(logLevel =>
{
    var services = new ServiceCollection();
    services.AddMarginalia(logLevel);
    return services.BuildServiceProvider();
});

return await command.Parse(args).InvokeAsync();
