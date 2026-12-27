using System.Text.Json;
using FluentValidation;

namespace QuranSchool.Application.Features.Submissions.Create;

public class CreateSubmissionCommandValidator : AbstractValidator<CreateSubmissionCommand>
{
    public const int MaxFiles = 20;

    public CreateSubmissionCommandValidator()
    {
        RuleFor(x => x.AssignmentId).NotEmpty();
        RuleFor(x => x.AnswerTitle).MaximumLength(200);
        RuleFor(x => x.AnswerText).MaximumLength(20_000);
        RuleFor(x => x.AnswerFormat)
            .MaximumLength(100_000)
            .Must(BeJson).WithMessage("Answer format must be valid JSON.");
        RuleFor(x => x.FileIds)
            .Must(ids => ids is null || ids.Count <= MaxFiles)
            .WithMessage($"A submission can have at most {MaxFiles} files.");
    }

    private static bool BeJson(string? value)
    {
        if (value is null)
        {
            return true;
        }

        try
        {
            using var _ = JsonDocument.Parse(value);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
