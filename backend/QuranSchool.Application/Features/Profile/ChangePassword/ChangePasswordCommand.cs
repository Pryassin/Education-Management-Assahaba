using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Profile.ChangePassword;

public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<Result>;
