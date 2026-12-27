using QuranSchool.Application.Features.Files;
using MediatR;
using QuranSchool.Application.Features.Submissions;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Files.Upload;

/// <param name="Content">A stream that can be read more than once.</param>
public record UploadFileCommand(Stream Content, string FileName, long SizeInBytes)
    : IRequest<Result<StoredFileResponse>>;
