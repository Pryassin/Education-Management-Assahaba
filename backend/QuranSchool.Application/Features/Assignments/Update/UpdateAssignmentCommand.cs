using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Assignments.Update;

/// <param name="FileIds">All files of the assignment, or null to keep the current ones.</param>
public record UpdateAssignmentCommand(
    Guid AssignmentId,
    string Title,
    string? Description,
    DateOnly DueDate,
    string? DescriptionFormat = null,
    List<Guid>? FileIds = null) : IRequest<Result>;
