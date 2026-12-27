using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Allocations.GetMy;

public record GroupStudentResponse(Guid Id, string FullName, Guid? PhotoId);

/// <summary>A class with the subject the teacher gives it. <c>Id</c> is the ID of the allocation.</summary>
/// <param name="HomeworkToGrade">How many submissions have no grade yet.</param>
public record TeacherGroupResponse(
    Guid Id,
    string ClassName,
    string SubjectName,
    int HomeworkToGrade,
    List<GroupStudentResponse> Students);

public record GetMyGroupsQuery(Guid TeacherId) : IRequest<Result<List<TeacherGroupResponse>>>;
