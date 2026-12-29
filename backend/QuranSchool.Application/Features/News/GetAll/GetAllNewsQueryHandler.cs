using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.News.GetAll;

public sealed class GetAllNewsQueryHandler : IRequestHandler<GetAllNewsQuery, Result<List<NewsResponse>>>
{
    private readonly INewsRepository _newsRepository;

    public GetAllNewsQueryHandler(INewsRepository newsRepository)
    {
        _newsRepository = newsRepository;
    }

    public async Task<Result<List<NewsResponse>>> Handle(GetAllNewsQuery request, CancellationToken cancellationToken)
    {
        var news = await _newsRepository.GetAllAsync(cancellationToken);

        return news
            .Select(n => new NewsResponse(n.Id, n.Title, n.Content, n.ImageId, n.CreatedAt))
            .ToList();
    }
}
