using MediatR;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Profile.SetPhoto;

/// <summary>A null <c>FileId</c> removes the photo.</summary>
public record SetProfilePhotoCommand(Guid UserId, Guid? FileId) : IRequest<Result>;
