namespace QuranSchool.Application.Abstractions.Storage;

public interface IFileStorage
{
    /// <summary>Saves the file under a new unique name, and returns that name.</summary>
    Task<string> SaveFileAsync(Stream fileStream, string extension, CancellationToken cancellationToken = default);

    /// <summary>Opens a saved file, or returns null if it does not exist.</summary>
    Stream? OpenFile(string storageName);
}
