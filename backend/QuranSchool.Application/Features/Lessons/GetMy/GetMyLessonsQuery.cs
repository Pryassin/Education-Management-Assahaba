using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Lessons.GetMy;

/// <param name="Day">0 is Sunday, 6 is Saturday.</param>
public record LessonResponse(
    Guid Id,
    DayOfWeek Day,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string ClassName,
    string SubjectName,
    string TeacherName,
    Guid? TeacherPhotoId);

public record GetMyLessonsQuery(Guid UserId) : IRequest<Result<List<LessonResponse>>>;
