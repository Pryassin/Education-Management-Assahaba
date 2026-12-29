using FluentAssertions;
using NSubstitute;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Profile.SetPhoto;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Features.Profile.SetPhoto;

public class SetProfilePhotoCommandHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IStoredFileRepository _files = Substitute.For<IStoredFileRepository>();

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        var result = await new SetProfilePhotoCommandHandler(_users, _files).Handle(new(Guid.NewGuid(), null), default);

        result.Error.Should().Be(DomainErrors.User.NotFound);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public async Task Handle_ShouldOnlyAcceptTheUsersOwnFile(bool isOwner, bool isAccepted)
    {
        var user = User.Create("u", "p", "f", UserRole.Student).Value;
        var owner = isOwner ? user.Id : Guid.NewGuid();
        var file = StoredFile.Create(owner, "me.png", "stored.png", "image/png", 10).Value;
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _files.GetByIdAsync(file.Id, Arg.Any<CancellationToken>()).Returns(file);

        var result = await new SetProfilePhotoCommandHandler(_users, _files).Handle(new(user.Id, file.Id), default);

        result.IsSuccess.Should().Be(isAccepted);
        user.PhotoId.Should().Be(isAccepted ? file.Id : null);
    }
}
