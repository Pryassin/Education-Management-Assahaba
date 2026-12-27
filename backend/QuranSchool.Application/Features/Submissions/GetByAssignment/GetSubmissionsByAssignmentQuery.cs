using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Submissions.GetByAssignment;

public record GetSubmissionsByAssignmentQuery(Guid AssignmentId) : IRequest<Result<List<AssignmentSubmissionResponse>>>;
