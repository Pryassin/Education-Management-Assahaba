using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Assignments.Delete;

public sealed class DeleteAssignmentCommandHandler : IRequestHandler<DeleteAssignmentCommand, Result>
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IUserContext _userContext;

    public DeleteAssignmentCommandHandler(IAssignmentRepository assignmentRepository, IUserContext userContext)
    {
        _assignmentRepository = assignmentRepository;
        _userContext = userContext;
    }

    public async Task<Result> Handle(DeleteAssignmentCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(request.AssignmentId, cancellationToken);
        if (assignment?.Allocation is null)
        {
            return Result.Failure(DomainErrors.Assignment.NotFound);
        }

        if (!_userContext.CanManage(assignment.Allocation))
        {
            return Result.Failure(DomainErrors.User.NotAuthorized);
        }

        await _assignmentRepository.DeleteAsync(assignment, cancellationToken);

        return Result.Success();
    }
}
