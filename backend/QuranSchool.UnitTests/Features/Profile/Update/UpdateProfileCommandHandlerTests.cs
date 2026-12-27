using FluentAssertions;
using NSubstitute;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Profile.Update;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Features.Profile.Update;

public class UpdateProfileCommandHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        var result = await new UpdateProfileCommandHandler(_users)
            .Handle(new(Guid.NewGuid(), null, null, null), default);

        result.Error.Should().Be(DomainErrors.User.NotFound);
    }

    [Fact]
    public async Task Handle_ShouldTrimDetails_AndRemoveEmptyOnes()
    {
        var user = User.Create("u", "p", "f", UserRole.Student).Value;
        user.UpdateContactDetails("old@example.com", "1", "Old street");
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var result = await new UpdateProfileCommandHandler(_users)
            .Handle(new(user.Id, " new@example.com ", " ", null), default);

        result.IsSuccess.Should().BeTrue();
        user.Email.Should().Be("new@example.com");
        user.PhoneNumber.Should().BeNull();
        user.Address.Should().BeNull();
        await _users.Received(1).UpdateAsync(user, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("student@example.com", true)]
    [InlineData("", true)]
    [InlineData(null, true)]
    [InlineData("student", false)]
    public void Validator_ShouldCheckTheEmail(string? email, bool isValid)
    {
        new UpdateProfileCommandValidator().Validate(new UpdateProfileCommand(Guid.NewGuid(), email, null, null))
            .IsValid.Should().Be(isValid);
    }
}
