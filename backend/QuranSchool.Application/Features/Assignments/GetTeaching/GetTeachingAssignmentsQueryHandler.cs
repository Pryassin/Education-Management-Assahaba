using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Assignments.GetTeaching;

public sealed class GetTeachingAssignmentsQueryHandler
    : IRequestHandler<GetTeachingAssignmentsQuery, Result<List<TeachingAssignmentResponse>>>
{
    private readonly IAssignmentRepository _assignmentRepository;

    public GetTeachingAssignmentsQueryHandler(IAssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Result<List<TeachingAssignmentResponse>>> Handle(
        GetTeachingAssignmentsQuery request,
        CancellationToken cancellationToken)
    {
        return await _assignmentRepository.GetForTeacherAsync(request.TeacherId, cancellationToken);
    }
}
