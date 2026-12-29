using FluentAssertions;
using QuranSchool.Application.Features.Submissions.Create;
using Xunit;

namespace QuranSchool.UnitTests.Features.Submissions.Create;

public class CreateSubmissionCommandValidatorTests
{
    private readonly CreateSubmissionCommandValidator _validator = new();
    private readonly CreateSubmissionCommand _valid = new(Guid.NewGuid(), Guid.NewGuid(), "Title", "Answer", """[{"bold":true}]""");

    [Fact]
    public void ShouldPass_WhenDataIsValid() => _validator.Validate(_valid).IsValid.Should().BeTrue();

    [Fact]
    public void ShouldFail_WhenTitleIsTooLong() =>
        _validator.Validate(_valid with { AnswerTitle = new string('a', 201) }).IsValid.Should().BeFalse();

    [Fact]
    public void ShouldFail_WhenTextIsTooLong() =>
        _validator.Validate(_valid with { AnswerText = new string('a', 20_001) }).IsValid.Should().BeFalse();

    [Theory]
    [InlineData("")]
    [InlineData("{not json")]
    public void ShouldFail_WhenFormatIsNotJson(string format) =>
        _validator.Validate(_valid with { AnswerFormat = format }).IsValid.Should().BeFalse();

    [Fact]
    public void ShouldFail_WhenThereAreTooManyFiles() =>
        _validator.Validate(_valid with { FileIds = Enumerable.Range(0, 21).Select(_ => Guid.NewGuid()).ToList() })
            .IsValid.Should().BeFalse();
}
