using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Abstractions.Storage;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Enums;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Files.Download;

public sealed class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, Result<FileDownload>>
{
    private readonly IFileStorage _fileStorage;
    private readonly IStoredFileRepository _fileRepository;
    private readonly INewsRepository _newsRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly IUserContext _userContext;

    public DownloadFileQueryHandler(
        IFileStorage fileStorage,
        IStoredFileRepository fileRepository,
        INewsRepository newsRepository,
        IUserRepository userRepository,
        IAllocationRepository allocationRepository,
        IUserContext userContext)
    {
        _fileStorage = fileStorage;
        _fileRepository = fileRepository;
        _newsRepository = newsRepository;
        _userRepository = userRepository;
        _allocationRepository = allocationRepository;
        _userContext = userContext;
    }

    public async Task<Result<FileDownload>> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
    {
        var file = await _fileRepository.GetByIdAsync(request.FileId, cancellationToken);
        if (file is null)
        {
            return Result<FileDownload>.Failure(DomainErrors.File.NotFound);
        }

        if (!await CanOpenAsync(file, cancellationToken))
        {
            return Result<FileDownload>.Failure(DomainErrors.User.NotAuthorized);
        }

        var content = _fileStorage.OpenFile(file.StorageName);
        if (content is null)
        {
            return Result<FileDownload>.Failure(DomainErrors.File.NotFound);
        }

        return new FileDownload(content, file.ContentType, file.FileName);
    }

    private async Task<bool> CanOpenAsync(StoredFile file, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(_userContext.UserId, cancellationToken);
        if (user is null)
        {
            return false;
        }

        if (file.OwnerId == user.Id || await _newsRepository.IsNewsImageAsync(file.Id, cancellationToken) ||
            await IsVisiblePhotoAsync(file, user, cancellationToken) ||
            await _fileRepository.IsAssignmentFileOfUserAsync(file.Id, user.Id, cancellationToken))
        {
            return true;
        }

        return user.Role switch
        {
            UserRole.Admin => true,
            UserRole.Teacher => await _fileRepository.IsSubmittedToTeacherAsync(file.Id, user.Id, cancellationToken),
            UserRole.Parent => await _userRepository.IsParentLinkedAsync(user.Id, file.OwnerId, cancellationToken),
            _ => false
        };
    }

    /// <summary>Everybody can see the photo of a teacher, and teachers the photos of their students.</summary>
    private async Task<bool> IsVisiblePhotoAsync(StoredFile file, User user, CancellationToken cancellationToken)
    {
        var owner = await _userRepository.GetByPhotoIdAsync(file.Id, cancellationToken);
        return owner?.Role switch
        {
            UserRole.Teacher => true,
            UserRole.Student => user.Role == UserRole.Teacher &&
                await _allocationRepository.IsStudentOfTeacherAsync(owner.Id, user.Id, cancellationToken),
            _ => false
        };
    }
}
