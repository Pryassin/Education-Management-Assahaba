using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Abstractions.Authentication;

public static class UserContextExtensions
{
    /// <summary>Whether the user is the teacher of the group, or an admin.</summary>
    public static bool CanManage(this IUserContext user, Allocation group) =>
        user.IsAdmin || user.UserId == group.TeacherId;
}
