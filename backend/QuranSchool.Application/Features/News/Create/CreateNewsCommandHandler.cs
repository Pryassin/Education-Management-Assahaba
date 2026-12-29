using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.News.Create;

public sealed class CreateNewsCommandHandler : IRequestHandler<CreateNewsCommand, Result<Guid>>
{
    private readonly INewsRepository _newsRepository;
    private readonly IStoredFileRepository _fileRepository;

    public CreateNewsCommandHandler(INewsRepository newsRepository, IStoredFileRepository fileRepository)
    {
        _newsRepository = newsRepository;
        _fileRepository = fileRepository;
    }

    public async Task<Result<Guid>> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
    {
        if (request.ImageId is { } imageId)
        {
            var image = await _fileRepository.GetByIdAsync(imageId, cancellationToken);

            // Everybody can open news images, so homework files are refused.
            if (image is null || image.SubmissionId is not null || !image.ContentType.StartsWith("image/"))
            {
                return Result<Guid>.Failure(DomainErrors.News.InvalidImage);
            }
        }

        var newsResult = NewsItem.Create(request.Title, request.Content, request.ImageId);
        if (newsResult.IsFailure)
        {
            return Result<Guid>.Failure(newsResult.Error);
        }

        await _newsRepository.AddAsync(newsResult.Value, cancellationToken);

        return newsResult.Value.Id;
    }
}
