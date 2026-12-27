using FluentAssertions;
using NSubstitute;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.News.Create;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Features.News.Create;

public class CreateNewsCommandHandlerTests
{
    private readonly INewsRepository _newsRepository = Substitute.For<INewsRepository>();
    private readonly IStoredFileRepository _fileRepository = Substitute.For<IStoredFileRepository>();

    [Theory]
    [InlineData("application/pdf", false)]
    [InlineData("image/png", true)]
    public async Task Handle_ShouldOnlyAcceptImages(string contentType, bool isAccepted)
    {
        var handler = new CreateNewsCommandHandler(_newsRepository, _fileRepository);
        var file = StoredFile.Create(Guid.NewGuid(), "file", "stored", contentType, 10).Value;
        _fileRepository.GetByIdAsync(file.Id, Arg.Any<CancellationToken>()).Returns(file);

        var result = await handler.Handle(new CreateNewsCommand("Title", "Content", file.Id), default);

        result.IsSuccess.Should().Be(isAccepted);
        if (!isAccepted)
        {
            result.Error.Should().Be(DomainErrors.News.InvalidImage);
        }
    }
}
