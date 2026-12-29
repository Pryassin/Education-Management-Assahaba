using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Profile.Get;

public sealed class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, Result<ProfileResponse>>
{
    private readonly IUserRepository _userRepository;

    public GetProfileQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<ProfileResponse>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result<ProfileResponse>.Failure(DomainErrors.User.NotFound);
        }

        return new ProfileResponse(
            user.Username,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.Address,
            user.PhotoId,
            user.DeletionRequestedAt);
    }
}
