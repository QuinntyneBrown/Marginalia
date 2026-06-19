namespace Marginalia.Output;

/// <summary>Copies text to the system clipboard when a provider is available.</summary>
public interface IClipboardService
{
    /// <summary>Attempts to place <paramref name="text"/> on the clipboard; returns <c>false</c> if no provider succeeds.</summary>
    Task<bool> TryCopyAsync(string text, CancellationToken cancellationToken = default);
}
