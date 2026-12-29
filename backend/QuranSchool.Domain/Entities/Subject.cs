using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Domain.Entities;

public class Subject : Entity
{
    private Subject(string name, string? description)
    {
        Name = name;
        Description = description;
    }

    private Subject()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public static Result<Subject> Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Subject>.Failure(DomainErrors.Subject.EmptyName);
        }

        return new Subject(name, description);
    }

    /// <param name="name">The new name.</param>
    /// <param name="description">The new description, or null to keep the current one.</param>
    public Result Update(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(DomainErrors.Subject.EmptyName);
        }

        Name = name;
        Description = description ?? Description;

        return Result.Success();
    }
}