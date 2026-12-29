using MediatR;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Enums;

namespace QuranSchool.Application.Features.Attendance.GetByGroup;

public record StudentAttendanceResponse(Guid StudentId, string StudentName, Guid? StudentPhotoId, AttendanceStatus Status);

/// <summary>The attendance of a group on one day.</summary>
public record GroupAttendanceResponse(Guid Id, DateOnly Date, List<StudentAttendanceResponse> Records);

/// <summary>All attendance of one of the teacher's groups.</summary>
/// <param name="AllocationId">The ID of the group.</param>
public record GetAttendanceByGroupQuery(Guid AllocationId, Guid TeacherId)
    : IRequest<Result<List<GroupAttendanceResponse>>>;
