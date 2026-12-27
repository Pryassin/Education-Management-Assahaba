using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Features.Submissions;

public record SubmissionFileResponse(Guid Id, string FileName, string ContentType, long SizeInBytes)
{
    public string FileUrl => $"/api/files/{Id}";
}

/// <summary>A submission as seen by the student who sent it. It is graded once <c>Grade</c> is set.</summary>
public record SubmissionResponse(
    Guid Id,
    string? AnswerTitle,
    string? AnswerText,
    string? AnswerFormat,
    List<SubmissionFileResponse> Files,
    decimal? Grade,
    string? Remarks,
    DateTime SubmittedAt);

/// <summary>A submission as seen by the teacher.</summary>
public record AssignmentSubmissionResponse(
    Guid Id,
    Guid AssignmentId,
    string AssignmentTitle,
    Guid StudentId,
    string StudentName,
    Guid? StudentPhotoId,
    string? AnswerTitle,
    string? AnswerText,
    string? AnswerFormat,
    List<SubmissionFileResponse> Files,
    decimal? Grade,
    string? Remarks,
    DateTime SubmittedAt)
{
    /// <summary>The assignment, the student and the files must be loaded.</summary>
    public static AssignmentSubmissionResponse From(Submission submission) => new(
        submission.Id,
        submission.AssignmentId,
        submission.Assignment?.Title ?? string.Empty,
        submission.StudentId,
        submission.Student?.FullName ?? string.Empty,
        submission.Student?.PhotoId,
        submission.AnswerTitle,
        submission.AnswerText,
        submission.AnswerFormat,
        submission.Files
            .OrderBy(f => f.CreatedAt)
            .Select(f => new SubmissionFileResponse(f.Id, f.FileName, f.ContentType, f.SizeInBytes))
            .ToList(),
        submission.Grade,
        submission.Remarks,
        submission.CreatedAt);
}
