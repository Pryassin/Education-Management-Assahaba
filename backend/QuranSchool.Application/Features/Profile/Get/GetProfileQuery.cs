using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Profile.Get;

public record ProfileResponse(
    string Username,
    string FullName,
    string? Email,
    string? PhoneNumber,
    string? Address,
    Guid? PhotoId,
    DateTime? DeletionRequestedAt);

public record GetProfileQuery(Guid UserId) : IRequest<Result<ProfileResponse>>;
