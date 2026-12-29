using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Domain.Entities;

public class Submission : Entity
{
    private Submission(
        Guid assignmentId,
        Guid studentId,
        string? answerTitle,
        string? answerText,
        string? answerFormat,
        List<StoredFile> files)
    {
        AssignmentId = assignmentId;
        StudentId = studentId;
        AnswerTitle = answerTitle;
        AnswerText = answerText;
        AnswerFormat = answerFormat;
        Files = files;
    }

    private Submission()
    {
    }

    public Guid AssignmentId { get; private set; }
    public Guid StudentId { get; private set; }
    public string? AnswerTitle { get; private set; }
    public string? AnswerText { get; private set; }

    /// <summary>Formatting of the answer (bold, colors...) as JSON written by the app.</summary>
    public string? AnswerFormat { get; private set; }
    public decimal? Grade { get; set; }
    public string? Remarks { get; set; }

    public Assignment? Assignment { get; set; }
    public User? Student { get; set; }
    public List<StoredFile> Files { get; private set; } = [];

    public static Result<Submission> Create(
        Guid assignmentId,
        Guid studentId,
        string? answerTitle,
        string? answerText,
        string? answerFormat = null,
        List<StoredFile>? files = null)
    {
        if (assignmentId == Guid.Empty)
        {
            return Result<Submission>.Failure(DomainErrors.Submission.EmptyAssignmentId);
        }

        if (studentId == Guid.Empty)
        {
            return Result<Submission>.Failure(DomainErrors.Submission.EmptyStudentId);
        }

        if (string.IsNullOrWhiteSpace(answerText) && files is not { Count: > 0 })
        {
            return Result<Submission>.Failure(DomainErrors.Submission.EmptyAnswer);
        }

        return new Submission(assignmentId, studentId, answerTitle, answerText, answerFormat, files ?? []);
    }

    public Result GradeSubmission(decimal grade, string? remarks)
    {
        if (grade < 0 || grade > 100)
        {
            return Result.Failure(DomainErrors.Submission.InvalidGrade);
        }

        Grade = grade;
        Remarks = remarks;

        return Result.Success();
    }
}