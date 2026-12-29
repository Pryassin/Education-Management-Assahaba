using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Users.AnswerDeletionRequest;

public sealed class AnswerDeletionRequestCommandHandler : IRequestHandler<AnswerDeletionRequestCommand, Result>
{
    private readonly IUserRepository _userRepository;

    public AnswerDeletionRequestCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(AnswerDeletionRequestCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(DomainErrors.User.NotFound);
        }

        // The user can take the request back before the admin answers.
        if (user.DeletionRequestedAt is null)
        {
            return Result.Failure(DomainErrors.User.NoDeletionRequest);
        }

        user.ClearDeletionRequest();
        user.IsDeleted = request.IsAccepted;
        await _userRepository.UpdateAsync(user, cancellationToken);

        return Result.Success();
    }
}
