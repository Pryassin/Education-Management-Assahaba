using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.News.GetAll;

public record NewsResponse(Guid Id, string Title, string Content, Guid? ImageId, DateTime CreatedAt);

public record GetAllNewsQuery : IRequest<Result<List<NewsResponse>>>;
