using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.News.Delete;

public record DeleteNewsCommand(Guid NewsId) : IRequest<Result>;
