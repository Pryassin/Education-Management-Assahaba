using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.News.Delete;

public sealed class DeleteNewsCommandHandler : IRequestHandler<DeleteNewsCommand, Result>
{
    private readonly INewsRepository _newsRepository;

    public DeleteNewsCommandHandler(INewsRepository newsRepository)
    {
        _newsRepository = newsRepository;
    }

    public async Task<Result> Handle(DeleteNewsCommand request, CancellationToken cancellationToken)
    {
        var news = await _newsRepository.GetByIdAsync(request.NewsId, cancellationToken);
        if (news is null)
        {
            return Result.Failure(DomainErrors.News.NotFound);
        }

        await _newsRepository.DeleteAsync(news, cancellationToken);

        return Result.Success();
    }
}
