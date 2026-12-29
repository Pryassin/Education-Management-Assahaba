using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Domain.Entities;

/// <summary>
/// An uploaded file. It belongs to a submission or an assignment once its owner sends it with one.
/// </summary>
public class StoredFile : Entity
{
    public const int MaxFileNameLength = 255;

    private StoredFile(Guid ownerId, string fileName, string storageName, string contentType, long sizeInBytes)
    {
        OwnerId = ownerId;
        FileName = fileName;
        StorageName = storageName;
        ContentType = contentType;
        SizeInBytes = sizeInBytes;
    }

    private StoredFile()
    {
    }

    public Guid OwnerId { get; private set; }
    public Guid? SubmissionId { get; private set; }
    public Guid? AssignmentId { get; private set; }

    /// <summary>The name shown to people.</summary>
    public string FileName { get; private set; } = string.Empty;

    /// <summary>The name on disk, chosen by the server.</summary>
    public string StorageName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeInBytes { get; private set; }

    public Submission? Submission { get; private set; }
    public Assignment? Assignment { get; private set; }

    public static Result<StoredFile> Create(
        Guid ownerId,
        string fileName,
        string storageName,
        string contentType,
        long sizeInBytes)
    {
        if (ownerId == Guid.Empty)
        {
            return Result<StoredFile>.Failure(DomainErrors.File.EmptyOwnerId);
        }

        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(storageName))
        {
            return Result<StoredFile>.Failure(DomainErrors.File.EmptyName);
        }

        return new StoredFile(ownerId, fileName, storageName, contentType, sizeInBytes);
    }
}
