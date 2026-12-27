using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Features.Files;

public record StoredFileResponse(Guid Id, string FileName, string ContentType, long SizeInBytes)
{
    public string FileUrl => $"/api/files/{Id}";

    /// <summary>In the order in which they were uploaded.</summary>
    public static List<StoredFileResponse> ListFrom(IEnumerable<StoredFile> files) =>
        files.OrderBy(f => f.CreatedAt)
            .Select(f => new StoredFileResponse(f.Id, f.FileName, f.ContentType, f.SizeInBytes))
            .ToList();
}
