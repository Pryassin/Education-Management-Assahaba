using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Assignments.Create;

public sealed class CreateAssignmentCommandHandler : IRequestHandler<CreateAssignmentCommand, Result<Guid>>
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly IStoredFileRepository _fileRepository;
    private readonly IUserContext _userContext;

    public CreateAssignmentCommandHandler(
        IAssignmentRepository assignmentRepository,
        IAllocationRepository allocationRepository,
        IStoredFileRepository fileRepository,
        IUserContext userContext)
    {
        _assignmentRepository = assignmentRepository;
        _allocationRepository = allocationRepository;
        _fileRepository = fileRepository;
        _userContext = userContext;
    }

    public async Task<Result<Guid>> Handle(CreateAssignmentCommand request, CancellationToken cancellationToken)
    {
        var allocation = await _allocationRepository.GetByIdAsync(request.AllocationId, cancellationToken);
        if (allocation is null)
        {
            return Result<Guid>.Failure(DomainErrors.Allocation.NotFound);
        }

        if (!_userContext.CanManage(allocation))
        {
            return Result<Guid>.Failure(DomainErrors.User.NotAuthorized);
        }

        var files = await _fileRepository.GetAllUnusedAsync(request.FileIds ?? [], _userContext.UserId, cancellationToken);
        if (files is null)
        {
            return Result<Guid>.Failure(DomainErrors.Assignment.InvalidFiles);
        }

        var assignmentResult = Assignment.Create(
            request.AllocationId,
            request.Title,
            request.Description,
            request.DueDate,
            request.DescriptionFormat,
            files);

        if (assignmentResult.IsFailure)
        {
            return Result<Guid>.Failure(assignmentResult.Error);
        }

        var assignment = assignmentResult.Value;

        await _assignmentRepository.AddAsync(assignment, cancellationToken);

        return assignment.Id;
    }
}
