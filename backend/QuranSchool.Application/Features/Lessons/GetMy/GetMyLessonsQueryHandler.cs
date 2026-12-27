using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Lessons.GetMy;

public sealed class GetMyLessonsQueryHandler : IRequestHandler<GetMyLessonsQuery, Result<List<LessonResponse>>>
{
    private readonly ILessonRepository _lessonRepository;

    public GetMyLessonsQueryHandler(ILessonRepository lessonRepository)
    {
        _lessonRepository = lessonRepository;
    }

    public async Task<Result<List<LessonResponse>>> Handle(GetMyLessonsQuery request, CancellationToken cancellationToken)
    {
        return await _lessonRepository.GetForStudentAsync(request.StudentId, cancellationToken);
    }
}
