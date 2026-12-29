using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Profile.Update;

public record UpdateProfileCommand(
    Guid UserId,
    string? Email,
    string? PhoneNumber,
    string? Address) : IRequest<Result>;
