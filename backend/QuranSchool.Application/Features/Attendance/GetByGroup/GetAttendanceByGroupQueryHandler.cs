using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Attendance.GetByGroup;

public sealed class GetAttendanceByGroupQueryHandler
    : IRequestHandler<GetAttendanceByGroupQuery, Result<List<GroupAttendanceResponse>>>
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IAllocationRepository _allocationRepository;

    public GetAttendanceByGroupQueryHandler(
        IAttendanceRepository attendanceRepository,
        IAllocationRepository allocationRepository)
    {
        _attendanceRepository = attendanceRepository;
        _allocationRepository = allocationRepository;
    }

    public async Task<Result<List<GroupAttendanceResponse>>> Handle(
        GetAttendanceByGroupQuery request,
        CancellationToken cancellationToken)
    {
        var allocation = await _allocationRepository.GetByIdAsync(request.AllocationId, cancellationToken);
        if (allocation is null)
        {
            return Result<List<GroupAttendanceResponse>>.Failure(DomainErrors.Allocation.NotFound);
        }

        if (allocation.TeacherId != request.TeacherId)
        {
            return Result<List<GroupAttendanceResponse>>.Failure(DomainErrors.User.NotAuthorized);
        }

        return await _attendanceRepository.GetByAllocationIdAsync(request.AllocationId, cancellationToken);
    }
}
