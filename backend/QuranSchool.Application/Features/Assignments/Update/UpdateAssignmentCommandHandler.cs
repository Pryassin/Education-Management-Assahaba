using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Assignments.Update;

public sealed class UpdateAssignmentCommandHandler : IRequestHandler<UpdateAssignmentCommand, Result>
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IStoredFileRepository _fileRepository;
    private readonly IUserContext _userContext;

    public UpdateAssignmentCommandHandler(
        IAssignmentRepository assignmentRepository,
        IStoredFileRepository fileRepository,
        IUserContext userContext)
    {
        _assignmentRepository = assignmentRepository;
        _fileRepository = fileRepository;
        _userContext = userContext;
    }

    public async Task<Result> Handle(UpdateAssignmentCommand request, CancellationToken cancellationToken)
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

        List<StoredFile>? files = null;
        if (request.FileIds is { } fileIds)
        {
            var kept = assignment.Files.Where(f => fileIds.Contains(f.Id)).ToList();
            var added = await _fileRepository.GetAllUnusedAsync(
                fileIds.Except(kept.Select(f => f.Id)), _userContext.UserId, cancellationToken);
            if (added is null)
            {
                return Result.Failure(DomainErrors.Assignment.InvalidFiles);
            }

            files = [.. kept, .. added];
        }

        var result = assignment.Update(
            request.Title,
            request.Description,
            request.DueDate,
            request.DescriptionFormat,
            files);
        if (result.IsFailure)
        {
            return result;
        }

        await _assignmentRepository.UpdateAsync(assignment, cancellationToken);

        return Result.Success();
    }
}
