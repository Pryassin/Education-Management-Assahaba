using FluentAssertions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;
using Xunit;

namespace QuranSchool.UnitTests.Domain.Entities;

public class NewsItemTests
{
    [Fact]
    public void Create_ShouldReturnFailure_WhenTitleOrContentIsEmpty()
    {
        NewsItem.Create(" ", "Content").Error.Should().Be(DomainErrors.News.EmptyTitle);
        NewsItem.Create("Title", " ").Error.Should().Be(DomainErrors.News.EmptyContent);
    }
}
