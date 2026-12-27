using System.Text.Json;
using FluentValidation;

namespace QuranSchool.Application.Common;

public static class ValidationExtensions
{
    private const int MaxFiles = 20;

    /// <summary>A long text written in the app.</summary>
    public static IRuleBuilderOptions<T, string?> MustBeWrittenText<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(20_000);

    /// <summary>The formatting of a written text. The app reads it, so only its size and syntax are checked.</summary>
    public static IRuleBuilderOptions<T, string?> MustBeTextFormat<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(100_000).Must(BeJson).WithMessage("The text format must be valid JSON.");

    public static IRuleBuilderOptions<T, List<Guid>?> MustNotHaveTooManyFiles<T>(this IRuleBuilder<T, List<Guid>?> rule) =>
        rule.Must(ids => ids is null || ids.Count <= MaxFiles).WithMessage($"At most {MaxFiles} files are allowed.");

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
