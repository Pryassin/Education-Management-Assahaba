using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.News.Create;

/// <param name="ImageId">An image that was uploaded before, or null.</param>
public record CreateNewsCommand(string Title, string Content, Guid? ImageId = null) : IRequest<Result<Guid>>;
