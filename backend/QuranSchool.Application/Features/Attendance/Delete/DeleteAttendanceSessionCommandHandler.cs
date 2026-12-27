using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Attendance.Delete;

public sealed class DeleteAttendanceSessionCommandHandler : IRequestHandler<DeleteAttendanceSessionCommand, Result>
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly IUserContext _userContext;

    public DeleteAttendanceSessionCommandHandler(
        IAttendanceRepository attendanceRepository,
        IAllocationRepository allocationRepository,
        IUserContext userContext)
    {
        _attendanceRepository = attendanceRepository;
        _allocationRepository = allocationRepository;
        _userContext = userContext;
    }

    public async Task<Result> Handle(DeleteAttendanceSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _attendanceRepository.GetSessionByIdAsync(request.SessionId, cancellationToken);
        if (session is null)
        {
             return Result.Failure(Error.NotFound("Attendance.SessionNotFound", "Attendance session not found."));
        }

        var allocation = await _allocationRepository.GetByIdAsync(session.AllocationId, cancellationToken);
        if (allocation is null || !_userContext.CanManage(allocation))
        {
            return Result.Failure(DomainErrors.User.NotAuthorized);
        }

        await _attendanceRepository.DeleteSessionAsync(session, cancellationToken);

        return Result.Success();
    }
}
