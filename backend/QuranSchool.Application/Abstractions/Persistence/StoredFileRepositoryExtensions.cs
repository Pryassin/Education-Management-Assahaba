using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Abstractions.Persistence;

public static class StoredFileRepositoryExtensions
{
    /// <summary>The files with these IDs, or null when the user cannot use one of them.</summary>
    public static async Task<List<StoredFile>?> GetAllUnusedAsync(
        this IStoredFileRepository repository,
        IEnumerable<Guid> ids,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var fileIds = ids.Distinct().ToList();
        if (fileIds.Count == 0)
        {
            return [];
        }

        var files = await repository.GetUnusedAsync(fileIds, ownerId, cancellationToken);
        return files.Count == fileIds.Count ? files : null;
    }
}
