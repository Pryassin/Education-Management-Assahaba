using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Profile.SetPhoto;

public sealed class SetProfilePhotoCommandHandler : IRequestHandler<SetProfilePhotoCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IStoredFileRepository _fileRepository;

    public SetProfilePhotoCommandHandler(IUserRepository userRepository, IStoredFileRepository fileRepository)
    {
        _userRepository = userRepository;
        _fileRepository = fileRepository;
    }

    public async Task<Result> Handle(SetProfilePhotoCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(DomainErrors.User.NotFound);
        }

        if (request.FileId is { } fileId)
        {
            var file = await _fileRepository.GetByIdAsync(fileId, cancellationToken);
            if (file is null || file.OwnerId != user.Id || !file.ContentType.StartsWith("image/"))
            {
                return Result.Failure(DomainErrors.User.InvalidPhoto);
            }
        }

        user.SetPhoto(request.FileId);
        await _userRepository.UpdateAsync(user, cancellationToken);

        return Result.Success();
    }
}
