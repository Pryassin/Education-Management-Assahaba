using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Submissions.GetByGroup;

/// <summary>What the students of one of the teacher's groups sent, for every assignment.</summary>
/// <param name="AllocationId">The ID of the group.</param>
public record GetSubmissionsByGroupQuery(Guid AllocationId, Guid TeacherId)
    : IRequest<Result<List<AssignmentSubmissionResponse>>>;
