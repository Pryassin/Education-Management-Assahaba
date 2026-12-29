using FluentAssertions;
using NSubstitute;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Lessons.Create;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Features.Lessons.Create;

public class CreateLessonCommandHandlerTests
{
    private readonly ILessonRepository _lessonRepository = Substitute.For<ILessonRepository>();
    private readonly IAllocationRepository _allocationRepository = Substitute.For<IAllocationRepository>();

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenAllocationNotFound()
    {
        var handler = new CreateLessonCommandHandler(_lessonRepository, _allocationRepository);
        var command = new CreateLessonCommand(Guid.NewGuid(), DayOfWeek.Monday, new(9, 0), new(10, 0));
        _allocationRepository.GetByIdAsync(command.AllocationId, Arg.Any<CancellationToken>())
            .Returns((Allocation?)null);

        var result = await handler.Handle(command, default);

        result.Error.Should().Be(DomainErrors.Allocation.NotFound);
        await _lessonRepository.DidNotReceive().AddAsync(Arg.Any<Lesson>(), Arg.Any<CancellationToken>());
    }
}
