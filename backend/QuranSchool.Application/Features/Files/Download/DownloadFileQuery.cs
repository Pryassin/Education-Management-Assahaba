using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Files.Download;

public record DownloadFileQuery(Guid FileId) : IRequest<Result<FileDownload>>;

public record FileDownload(Stream Content, string ContentType, string FileName);
