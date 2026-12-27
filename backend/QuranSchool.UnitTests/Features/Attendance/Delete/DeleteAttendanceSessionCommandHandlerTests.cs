using FluentAssertions;
using NSubstitute;
using Xunit;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Attendance.Delete;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.UnitTests.Features.Attendance.Delete;

public class DeleteAttendanceSessionCommandHandlerTests
{
    private readonly IAttendanceRepository _attendanceRepositoryMock;
    private readonly IAllocationRepository _allocationRepositoryMock = Substitute.For<IAllocationRepository>();
    private readonly IUserContext _userContextMock = Substitute.For<IUserContext>();
    private readonly DeleteAttendanceSessionCommandHandler _handler;

    public DeleteAttendanceSessionCommandHandlerTests()
    {
        _attendanceRepositoryMock = Substitute.For<IAttendanceRepository>();
        _handler = new DeleteAttendanceSessionCommandHandler(
            _attendanceRepositoryMock,
            _allocationRepositoryMock,
            _userContextMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenSessionNotFound()
    {
        var command = new DeleteAttendanceSessionCommand(Guid.NewGuid());
        _attendanceRepositoryMock.GetSessionByIdAsync(command.SessionId, Arg.Any<CancellationToken>())
            .Returns((AttendanceSession?)null);

        var result = await _handler.Handle(command, default);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Attendance.SessionNotFound");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_ShouldDeleteTheSession_OnlyForTheTeacherOfTheGroup(bool isOwner)
    {
        var command = new DeleteAttendanceSessionCommand(Guid.NewGuid());
        var allocation = Allocation.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()).Value;
        var session = AttendanceSession.Create(allocation.Id, DateOnly.FromDateTime(DateTime.Now)).Value;

        _attendanceRepositoryMock.GetSessionByIdAsync(command.SessionId, Arg.Any<CancellationToken>())
            .Returns(session);
        _allocationRepositoryMock.GetByIdAsync(allocation.Id, Arg.Any<CancellationToken>())
            .Returns(allocation);
        _userContextMock.UserId.Returns(isOwner ? allocation.TeacherId : Guid.NewGuid());

        var result = await _handler.Handle(command, default);

        result.IsSuccess.Should().Be(isOwner);
        await _attendanceRepositoryMock.Received(isOwner ? 1 : 0)
            .DeleteSessionAsync(session, Arg.Any<CancellationToken>());
    }
}
