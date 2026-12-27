using FluentAssertions;
using NSubstitute;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Users.AnswerDeletionRequest;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Features.Users.AnswerDeletionRequest;

public class AnswerDeletionRequestCommandHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly User _user = User.Create("u", "p", "f", UserRole.Student).Value;

    public AnswerDeletionRequestCommandHandlerTests()
    {
        _users.GetByIdAsync(_user.Id, Arg.Any<CancellationToken>()).Returns(_user);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_ShouldOnlyDeleteTheAccount_WhenAccepted(bool isAccepted)
    {
        _user.RequestDeletion();

        var result = await new AnswerDeletionRequestCommandHandler(_users).Handle(new(_user.Id, isAccepted), default);

        result.IsSuccess.Should().BeTrue();
        _user.IsDeleted.Should().Be(isAccepted);
        _user.DeletionRequestedAt.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenThereIsNoRequest()
    {
        var result = await new AnswerDeletionRequestCommandHandler(_users).Handle(new(_user.Id, true), default);

        result.Error.Should().Be(DomainErrors.User.NoDeletionRequest);
        _user.IsDeleted.Should().BeFalse();
    }
}
