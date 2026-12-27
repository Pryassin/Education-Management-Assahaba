using QuranSchool.Application.Features.Files;
using MediatR;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Abstractions.Storage;
using QuranSchool.Application.Features.Submissions;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Files.Upload;

public sealed class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Result<StoredFileResponse>>
{
    public const long MaxSizeInBytes = 10 * 1024 * 1024;

    private readonly IFileStorage _fileStorage;
    private readonly IStoredFileRepository _fileRepository;
    private readonly IUserContext _userContext;

    public UploadFileCommandHandler(
        IFileStorage fileStorage,
        IStoredFileRepository fileRepository,
        IUserContext userContext)
    {
        _fileStorage = fileStorage;
        _fileRepository = fileRepository;
        _userContext = userContext;
    }

    public async Task<Result<StoredFileResponse>> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        if (request.SizeInBytes <= 0)
        {
            return Result<StoredFileResponse>.Failure(DomainErrors.File.Empty);
        }

        if (request.SizeInBytes > MaxSizeInBytes)
        {
            return Result<StoredFileResponse>.Failure(DomainErrors.File.TooLarge);
        }

        var type = await FileType.DetectAsync(request.Content, cancellationToken);
        if (type is null)
        {
            return Result<StoredFileResponse>.Failure(DomainErrors.File.InvalidType);
        }

        var storageName = await _fileStorage.SaveFileAsync(request.Content, type.Extensions[0], cancellationToken);

        var fileResult = StoredFile.Create(
            _userContext.UserId,
            type.CleanFileName(request.FileName, StoredFile.MaxFileNameLength),
            storageName,
            type.ContentType,
            request.SizeInBytes);

        if (fileResult.IsFailure)
        {
            return Result<StoredFileResponse>.Failure(fileResult.Error);
        }

        var file = fileResult.Value;
        await _fileRepository.AddAsync(file, cancellationToken);

        return new StoredFileResponse(file.Id, file.FileName, file.ContentType, file.SizeInBytes);
    }
}
