using MediatR;
using QuranSchool.Application.Features.Files;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Assignments.GetTeaching;

/// <summary>An assignment as seen by the teacher who gave it.</summary>
public record TeachingAssignmentResponse(
    Guid Id,
    Guid AllocationId,
    string ClassName,
    string SubjectName,
    string Title,
    string? Description,
    string? DescriptionFormat,
    DateOnly DueDate,
    DateTime CreatedAt,
    List<StoredFileResponse> Files);

public record GetTeachingAssignmentsQuery(Guid TeacherId) : IRequest<Result<List<TeachingAssignmentResponse>>>;
