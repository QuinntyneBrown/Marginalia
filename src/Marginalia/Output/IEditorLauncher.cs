namespace Marginalia.Output;

/// <summary>Opens a file in the user's editor.</summary>
public interface IEditorLauncher
{
    /// <summary>Attempts to open <paramref name="path"/>; returns <c>false</c> if the editor could not be launched.</summary>
    bool TryOpen(string path);
}
