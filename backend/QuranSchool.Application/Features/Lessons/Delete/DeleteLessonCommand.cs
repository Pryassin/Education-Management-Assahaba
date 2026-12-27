using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Lessons.Delete;

public record DeleteLessonCommand(Guid LessonId) : IRequest<Result>;
