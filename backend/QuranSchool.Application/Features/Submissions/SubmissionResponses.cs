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
    Guid StudentId,
    string StudentName,
    string? AnswerTitle,
    string? AnswerText,
    string? AnswerFormat,
    List<SubmissionFileResponse> Files,
    decimal? Grade,
    string? Remarks,
    DateTime SubmittedAt);
