using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Lessons.Create;

public record CreateLessonCommand(
    Guid AllocationId,
    DayOfWeek Day,
    TimeOnly StartTime,
    TimeOnly EndTime) : IRequest<Result<Guid>>;
