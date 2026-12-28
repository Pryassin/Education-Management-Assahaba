using FluentAssertions;
using QuranSchool.Application.Features.Users;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Features.Users;

public class PasswordPolicyTests
{
    [Theory]
    [InlineData("river 72", UserRole.Student)]
    [InlineData("river 72", UserRole.Teacher)]
    [InlineData("blue river 7", UserRole.Admin)]
    public void Check_ShouldAccept_LongEnoughPasswords(string password, UserRole role) =>
        PasswordPolicy.Check(password, "amine.h", role).Should().BeNull();

    [Fact]
    public void Check_ShouldRefuse_ShortPasswords()
    {
        PasswordPolicy.Check("river 7", "amine.h", UserRole.Parent).Should().Be(DomainErrors.User.ShortPassword);
        PasswordPolicy.Check("blue river7", "amine.h", UserRole.Admin).Should().Be(DomainErrors.User.ShortAdminPassword);
    }

    [Theory]
    [InlineData("Password123")]
    [InlineData("AZERTY123")]
    [InlineData("zzzzzzzzzz")]
    [InlineData("Amine.H2026")]
    public void Check_ShouldRefuse_EasyPasswords(string password) =>
        PasswordPolicy.Check(password, "amine.h", UserRole.Student).Should().Be(DomainErrors.User.EasyPassword);

    [Fact]
    public void Check_ShouldIgnore_VeryShortUsernames() =>
        PasswordPolicy.Check("small river", "al", UserRole.Student).Should().BeNull();
}
