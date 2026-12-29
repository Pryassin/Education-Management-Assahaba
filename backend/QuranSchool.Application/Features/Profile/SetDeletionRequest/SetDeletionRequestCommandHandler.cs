using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Profile.SetDeletionRequest;

public sealed class SetDeletionRequestCommandHandler : IRequestHandler<SetDeletionRequestCommand, Result>
{
    private readonly IUserRepository _userRepository;

    public SetDeletionRequestCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(SetDeletionRequestCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(DomainErrors.User.NotFound);
        }

        if (request.IsRequested)
        {
            user.RequestDeletion();
        }
        else
        {
            user.ClearDeletionRequest();
        }

        await _userRepository.UpdateAsync(user, cancellationToken);

        return Result.Success();
    }
}
