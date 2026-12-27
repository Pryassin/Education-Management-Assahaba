using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Submissions.GetByAssignment;

public sealed class GetSubmissionsByAssignmentQueryHandler
    : IRequestHandler<GetSubmissionsByAssignmentQuery, Result<List<AssignmentSubmissionResponse>>>
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserContext _userContext;

    public GetSubmissionsByAssignmentQueryHandler(
        ISubmissionRepository submissionRepository,
        IAssignmentRepository assignmentRepository,
        IUserRepository userRepository,
        IUserContext userContext)
    {
        _submissionRepository = submissionRepository;
        _assignmentRepository = assignmentRepository;
        _userRepository = userRepository;
        _userContext = userContext;
    }

    public async Task<Result<List<AssignmentSubmissionResponse>>> Handle(
        GetSubmissionsByAssignmentQuery request,
        CancellationToken cancellationToken)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(request.AssignmentId, cancellationToken);
        if (assignment?.Allocation is null)
        {
            return Result<List<AssignmentSubmissionResponse>>.Failure(DomainErrors.Assignment.NotFound);
        }

        var user = await _userRepository.GetByIdAsync(_userContext.UserId, cancellationToken);
        if (user?.Role != UserRole.Admin && assignment.Allocation.TeacherId != user?.Id)
        {
            return Result<List<AssignmentSubmissionResponse>>.Failure(DomainErrors.User.NotAuthorized);
        }

        var submissions = await _submissionRepository.GetByAssignmentIdAsync(request.AssignmentId, cancellationToken);

        return submissions.ConvertAll(AssignmentSubmissionResponse.From);
    }
}
