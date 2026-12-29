using QuranSchool.Application.Features.Files;
using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Features.Submissions;

/// <summary>A submission as seen by the student who sent it. It is graded once <c>Grade</c> is set.</summary>
public record SubmissionResponse(
    Guid Id,
    string? AnswerTitle,
    string? AnswerText,
    string? AnswerFormat,
    List<StoredFileResponse> Files,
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
    List<StoredFileResponse> Files,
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
        StoredFileResponse.ListFrom(submission.Files),
        submission.Grade,
        submission.Remarks,
        submission.CreatedAt);
}
