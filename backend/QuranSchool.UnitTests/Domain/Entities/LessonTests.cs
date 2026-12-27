using FluentAssertions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Domain.Entities;

public class LessonTests
{
    [Fact]
    public void Create_ShouldReturnFailure_WhenAllocationIdIsEmpty()
    {
        var result = Lesson.Create(Guid.Empty, DayOfWeek.Monday, new(9, 0), new(10, 0));
        result.Error.Should().Be(DomainErrors.Lesson.EmptyAllocationId);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(8)]
    public void Create_ShouldReturnFailure_WhenItDoesNotEndAfterItStarts(int endHour)
    {
        var result = Lesson.Create(Guid.NewGuid(), DayOfWeek.Monday, new(9, 0), new(endHour, 0));
        result.Error.Should().Be(DomainErrors.Lesson.InvalidTime);
    }
}
