using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Submissions.Create;

public record CreateSubmissionCommand(
    Guid AssignmentId,
    Guid StudentId,
    string? AnswerTitle = null,
    string? AnswerText = null,
    string? AnswerFormat = null,
    List<Guid>? FileIds = null) : IRequest<Result<Guid>>;
