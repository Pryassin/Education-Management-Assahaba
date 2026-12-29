using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Submissions.GetByGroup;

public sealed class GetSubmissionsByGroupQueryHandler
    : IRequestHandler<GetSubmissionsByGroupQuery, Result<List<AssignmentSubmissionResponse>>>
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IAllocationRepository _allocationRepository;

    public GetSubmissionsByGroupQueryHandler(
        ISubmissionRepository submissionRepository,
        IAllocationRepository allocationRepository)
    {
        _submissionRepository = submissionRepository;
        _allocationRepository = allocationRepository;
    }

    public async Task<Result<List<AssignmentSubmissionResponse>>> Handle(
        GetSubmissionsByGroupQuery request,
        CancellationToken cancellationToken)
    {
        var allocation = await _allocationRepository.GetByIdAsync(request.AllocationId, cancellationToken);
        if (allocation is null)
        {
            return Result<List<AssignmentSubmissionResponse>>.Failure(DomainErrors.Allocation.NotFound);
        }

        if (allocation.TeacherId != request.TeacherId)
        {
            return Result<List<AssignmentSubmissionResponse>>.Failure(DomainErrors.User.NotAuthorized);
        }

        var submissions = await _submissionRepository.GetByAllocationIdAsync(request.AllocationId, cancellationToken);
        return submissions.ConvertAll(AssignmentSubmissionResponse.From);
    }
}
