using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Classes.GetMy;

/// <summary>A subject taught to a class. <c>Id</c> is the ID of the allocation.</summary>
public record CourseResponse(Guid Id, string SubjectName, string? Description, string TeacherName, Guid? TeacherPhotoId);

public record StudentClassResponse(Guid Id, string Name, List<CourseResponse> Courses);

public record GetMyClassesQuery(Guid StudentId) : IRequest<Result<List<StudentClassResponse>>>;
