using MediatR;
using QuranSchool.Application.Features.Files;
using QuranSchool.Application.Features.Submissions;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Assignments.GetMy;

public record AssignmentResponse(
    Guid Id,
    Guid AllocationId,
    string Title,
    string? Description,
    DateOnly DueDate,
    DateTime CreatedAt,
    string SubjectName,
    string ClassName,
    string TeacherName,
    SubmissionResponse? Submission,
    Guid? TeacherPhotoId = null,
    string? DescriptionFormat = null,
    List<StoredFileResponse>? Files = null);

/// <param name="ParentId">Set when a parent asks. The list is empty if the student is not their child.</param>
public record GetMyAssignmentsQuery(Guid StudentId, Guid? ParentId = null) : IRequest<Result<List<AssignmentResponse>>>;
