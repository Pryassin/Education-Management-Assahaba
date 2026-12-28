using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Users.GetById;

public record PersonResponse(Guid Id, string Username, string FullName);

/// <summary>A class of a student. <c>EnrollmentId</c> is needed to remove the student from it.</summary>
public record UserClassResponse(Guid EnrollmentId, Guid ClassId, string ClassName, List<string> Subjects);

/// <summary>A subject that a teacher gives to a class.</summary>
public record UserGroupResponse(Guid AllocationId, Guid ClassId, string ClassName, string SubjectName);

public record ChildResponse(Guid Id, string Username, string FullName, List<string> Classes);

/// <summary>Lists that do not apply to the role of the user are empty.</summary>
public record UserDetailsResponse(
    Guid Id,
    string Username,
    string FullName,
    string Role,
    string? Email,
    string? PhoneNumber,
    string? Address,
    Guid? PhotoId,
    List<UserClassResponse> Classes,
    List<UserGroupResponse> Groups,
    List<PersonResponse> Parents,
    List<ChildResponse> Children);

public record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDetailsResponse>>;
