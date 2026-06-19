namespace Marginalia.Output;

/// <summary>Persists a rendered report to disk.</summary>
public interface IReportWriter
{
    /// <summary>
    /// Writes <paramref name="content"/> to <paramref name="outputPath"/>, creating directories as
    /// needed, and returns the absolute path that was written.
    /// </summary>
    Task<string> WriteAsync(string content, string outputPath, CancellationToken cancellationToken = default);
}
