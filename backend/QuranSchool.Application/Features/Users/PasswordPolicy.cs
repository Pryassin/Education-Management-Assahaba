using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Users;

/// <summary>The rules for every new password. Passwords from before these rules keep working.</summary>
public static class PasswordPolicy
{
    public const int MinLength = 8;

    /// <summary>Admins can see and change everything.</summary>
    public const int MinAdminLength = 12;

    /// <summary>A very short username, like "al", can be part of a good password by chance.</summary>
    private const int MinUsernameLength = 4;

    /// <summary>The first ones that people try, and long enough to pass the other rule.</summary>
    private static readonly HashSet<string> Common = new(StringComparer.OrdinalIgnoreCase)
    {
        "12345678", "123456789", "1234567890", "123456789012", "1234567891011", "123123123", "11111111", "00000000",
        "87654321", "password", "password1", "password12", "password123", "password1234", "passw0rd", "motdepasse",
        "motdepasse1", "motdepasse123", "qwertyui", "qwertyuiop", "qwerty123", "qwerty123456", "azertyui", "azertyuiop",
        "azerty123", "azerty123456", "1q2w3e4r", "1q2w3e4r5t6y", "iloveyou", "abcd1234", "abcdefgh", "welcome123",
        "administrator", "admin1234", "bismillah", "bismillah123", "assahaba", "assahaba123", "assahaba1234"
    };

    /// <summary>Returns what is wrong with the password, or null when it can be used.</summary>
    public static Error? Check(string password, string username, UserRole role)
    {
        if (role == UserRole.Admin && password.Length < MinAdminLength)
        {
            return DomainErrors.User.ShortAdminPassword;
        }

        if (password.Length < MinLength)
        {
            return DomainErrors.User.ShortPassword;
        }

        var name = username.Trim();
        var hasUsername = name.Length >= MinUsernameLength && password.Contains(name, StringComparison.OrdinalIgnoreCase);
        var isOneCharacter = password.Distinct().Count() == 1;
        return hasUsername || isOneCharacter || Common.Contains(password.Trim()) ? DomainErrors.User.EasyPassword : null;
    }
}
