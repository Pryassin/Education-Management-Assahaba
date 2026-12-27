using FluentAssertions;
using NSubstitute;
using Xunit;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Assignments.GetMy;

namespace QuranSchool.UnitTests.Features.Assignments.GetMy;

public class GetMyAssignmentsQueryHandlerTests
{
    private readonly IAssignmentRepository _assignmentRepositoryMock = Substitute.For<IAssignmentRepository>();
    private readonly IUserRepository _userRepositoryMock = Substitute.For<IUserRepository>();
    private readonly GetMyAssignmentsQueryHandler _handler;
    private readonly Guid _studentId = Guid.NewGuid();

    public GetMyAssignmentsQueryHandlerTests()
    {
        _handler = new GetMyAssignmentsQueryHandler(_assignmentRepositoryMock, _userRepositoryMock);
        _assignmentRepositoryMock.GetForStudentAsync(_studentId, Arg.Any<CancellationToken>()).Returns(
        [
            new AssignmentResponse(Guid.NewGuid(), Guid.NewGuid(), "T", "D", DateOnly.MaxValue, DateTime.UtcNow, "Subject", "Class", "Teacher", null)
        ]);
    }

    [Fact]
    public async Task Handle_ShouldReturnAssignmentsForStudent()
    {
        var result = await _handler.Handle(new GetMyAssignmentsQuery(_studentId), default);

        result.Value.Should().HaveCount(1);
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task Handle_ShouldOnlyShowParentsTheirOwnChildren(bool isLinked, int expectedCount)
    {
        var parentId = Guid.NewGuid();
        _userRepositoryMock.IsParentLinkedAsync(parentId, _studentId, Arg.Any<CancellationToken>()).Returns(isLinked);

        var result = await _handler.Handle(new GetMyAssignmentsQuery(_studentId, parentId), default);

        result.Value.Should().HaveCount(expectedCount);
    }
}
