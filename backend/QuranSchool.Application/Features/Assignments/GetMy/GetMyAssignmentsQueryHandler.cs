using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Assignments.GetMy;

public sealed class GetMyAssignmentsQueryHandler : IRequestHandler<GetMyAssignmentsQuery, Result<List<AssignmentResponse>>>
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IUserRepository _userRepository;

    public GetMyAssignmentsQueryHandler(
        IAssignmentRepository assignmentRepository,
        IUserRepository userRepository)
    {
        _assignmentRepository = assignmentRepository;
        _userRepository = userRepository;
    }

    public async Task<Result<List<AssignmentResponse>>> Handle(GetMyAssignmentsQuery request, CancellationToken cancellationToken)
    {
        if (request.ParentId is { } parentId &&
            !await _userRepository.IsParentLinkedAsync(parentId, request.StudentId, cancellationToken))
        {
            return new List<AssignmentResponse>();
        }

        return await _assignmentRepository.GetForStudentAsync(request.StudentId, cancellationToken);
    }
}
