using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Domain.Entities;

public class Assignment : Entity
{
    private Assignment(
        Guid allocationId,
        string title,
        string? description,
        DateOnly dueDate,
        string? descriptionFormat,
        List<StoredFile> files)
    {
        AllocationId = allocationId;
        Title = title;
        Description = description;
        DueDate = dueDate;
        DescriptionFormat = descriptionFormat;
        Files = files;
    }

    private Assignment()
    {
    }

    public Guid AllocationId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    /// <summary>Formatting of the description (bold, colors...) as JSON written by the app.</summary>
    public string? DescriptionFormat { get; private set; }
    public DateOnly DueDate { get; private set; }

    public Allocation? Allocation { get; set; }
    public List<StoredFile> Files { get; private set; } = [];

    public static Result<Assignment> Create(
        Guid allocationId,
        string title,
        string? description,
        DateOnly dueDate,
        string? descriptionFormat = null,
        List<StoredFile>? files = null)
    {
        if (allocationId == Guid.Empty)
        {
            return Result<Assignment>.Failure(DomainErrors.Assignment.EmptyAllocationId);
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            return Result<Assignment>.Failure(DomainErrors.Assignment.EmptyTitle);
        }

        return new Assignment(allocationId, title, description, dueDate, descriptionFormat, files ?? []);
    }

    /// <param name="files">All files of the assignment, or null to keep the current ones.</param>
    public Result Update(
        string title,
        string? description,
        DateOnly dueDate,
        string? descriptionFormat = null,
        List<StoredFile>? files = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return Result.Failure(DomainErrors.Assignment.EmptyTitle);
        }

        Title = title;
        Description = description;
        DueDate = dueDate;
        DescriptionFormat = descriptionFormat;
        Files = files ?? Files;

        return Result.Success();
    }
}