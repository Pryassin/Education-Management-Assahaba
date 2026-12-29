using FluentAssertions;
using QuranSchool.Infrastructure.Storage;
using Xunit;

namespace QuranSchool.IntegrationTests.Infrastructure.Storage;

public class LocalFileStorageTests
{
    private readonly LocalFileStorage _storage = new();

    [Fact]
    public async Task SaveFileAsync_ShouldSaveFile_WhenValidStreamProvided()
    {
        var content = "test content"u8.ToArray();

        var storageName = await _storage.SaveFileAsync(new MemoryStream(content), ".pdf");

        try
        {
            storageName.Should().EndWith(".pdf");
            using var saved = new MemoryStream();
            await using (var stream = _storage.OpenFile(storageName)!)
            {
                await stream.CopyToAsync(saved);
            }

            saved.ToArray().Should().Equal(content);
        }
        finally
        {
            File.Delete(Path.Combine(Directory.GetCurrentDirectory(), "uploads", storageName));
        }
    }

    [Theory]
    [InlineData("missing.pdf")]
    [InlineData("../QuranSchool.API.dll")]
    public void OpenFile_ShouldReturnNull_WhenFileIsNotInUploads(string storageName)
    {
        _storage.OpenFile(storageName).Should().BeNull();
    }
}
