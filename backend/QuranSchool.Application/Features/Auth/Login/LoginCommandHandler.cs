using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    /// <summary>A hash of nothing, checked when the username does not exist.</summary>
    private static string? _unknownUserHash;

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILoginAttempts _attempts;
    private readonly IUserContext _userContext;
    private readonly SessionIssuer _sessions;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ILoginAttempts attempts,
        IUserContext userContext,
        SessionIssuer sessions)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _attempts = attempts;
        _userContext = userContext;
        _sessions = sessions;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var address = _userContext.ClientAddress;
        if (!_attempts.TryStart(request.Username, address))
        {
            return Result<LoginResponse>.Failure(DomainErrors.Auth.TooManyAttempts);
        }

        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);

        // An unknown username takes as long as a wrong password, so nobody can find out which usernames exist.
        var hash = user?.PasswordHash ?? (_unknownUserHash ??= _passwordHasher.Hash(Guid.NewGuid().ToString()));
        if (!_passwordHasher.Verify(request.Password, hash) || user is null)
        {
            return Result<LoginResponse>.Failure(DomainErrors.Auth.InvalidCredentials);
        }

        _attempts.Succeed(request.Username, address);
        return await _sessions.StartAsync(user, request.StaySignedIn, cancellationToken);
    }
}
