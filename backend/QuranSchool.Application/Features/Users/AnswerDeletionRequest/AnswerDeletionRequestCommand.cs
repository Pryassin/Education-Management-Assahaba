using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Users.AnswerDeletionRequest;

/// <summary>Accepting deletes the account. Rejecting only removes the request.</summary>
public record AnswerDeletionRequestCommand(Guid UserId, bool IsAccepted) : IRequest<Result>;
