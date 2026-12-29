using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Profile.SetDeletionRequest;

/// <summary>Asks to delete the user's account, or takes the request back.</summary>
public record SetDeletionRequestCommand(Guid UserId, bool IsRequested) : IRequest<Result>;
