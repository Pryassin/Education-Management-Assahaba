using MediatR;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Enums;

namespace QuranSchool.Application.Features.Attendance.GetMy;

public record AttendanceResponse(
    Guid Id,
    DateOnly Date,
    string ClassName,
    string SubjectName,
    string TeacherName,
    AttendanceStatus Status,
    Guid? TeacherPhotoId);

/// <param name="ParentId">Set when a parent asks. The list is empty if the student is not their child.</param>
public record GetMyAttendanceQuery(Guid StudentId, Guid? ParentId = null) : IRequest<Result<List<AttendanceResponse>>>;
