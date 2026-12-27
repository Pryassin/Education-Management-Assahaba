using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Lessons.Create;

public sealed class CreateLessonCommandHandler : IRequestHandler<CreateLessonCommand, Result<Guid>>
{
    private readonly ILessonRepository _lessonRepository;
    private readonly IAllocationRepository _allocationRepository;

    public CreateLessonCommandHandler(ILessonRepository lessonRepository, IAllocationRepository allocationRepository)
    {
        _lessonRepository = lessonRepository;
        _allocationRepository = allocationRepository;
    }

    public async Task<Result<Guid>> Handle(CreateLessonCommand request, CancellationToken cancellationToken)
    {
        if (await _allocationRepository.GetByIdAsync(request.AllocationId, cancellationToken) is null)
        {
            return Result<Guid>.Failure(DomainErrors.Allocation.NotFound);
        }

        var lessonResult = Lesson.Create(request.AllocationId, request.Day, request.StartTime, request.EndTime);
        if (lessonResult.IsFailure)
        {
            return Result<Guid>.Failure(lessonResult.Error);
        }

        await _lessonRepository.AddAsync(lessonResult.Value, cancellationToken);

        return lessonResult.Value.Id;
    }
}
