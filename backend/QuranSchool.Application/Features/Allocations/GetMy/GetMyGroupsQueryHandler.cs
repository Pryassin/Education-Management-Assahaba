using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Allocations.GetMy;

public sealed class GetMyGroupsQueryHandler : IRequestHandler<GetMyGroupsQuery, Result<List<TeacherGroupResponse>>>
{
    private readonly IAllocationRepository _allocationRepository;

    public GetMyGroupsQueryHandler(IAllocationRepository allocationRepository)
    {
        _allocationRepository = allocationRepository;
    }

    public async Task<Result<List<TeacherGroupResponse>>> Handle(GetMyGroupsQuery request, CancellationToken cancellationToken)
    {
        return await _allocationRepository.GetGroupsOfTeacherAsync(request.TeacherId, cancellationToken);
    }
}
