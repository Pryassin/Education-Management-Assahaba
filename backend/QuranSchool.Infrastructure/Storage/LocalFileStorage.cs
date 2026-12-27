using QuranSchool.Application.Abstractions.Storage;

namespace QuranSchool.Infrastructure.Storage;

public class LocalFileStorage : IFileStorage
{
    private const string UploadsFolder = "uploads";

    private static string UploadPath => Path.Combine(Directory.GetCurrentDirectory(), UploadsFolder);

    public async Task<string> SaveFileAsync(Stream fileStream, string extension, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(UploadPath);

        // The name sent by the user is never used on disk.
        var storageName = $"{Guid.NewGuid()}{extension}";

        await using var stream = new FileStream(Path.Combine(UploadPath, storageName), FileMode.CreateNew);
        await fileStream.CopyToAsync(stream, cancellationToken);

        return storageName;
    }

    public Stream? OpenFile(string storageName)
    {
        // GetFileName keeps the path inside the uploads folder.
        var path = Path.Combine(UploadPath, Path.GetFileName(storageName));

        return File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
    }
}
