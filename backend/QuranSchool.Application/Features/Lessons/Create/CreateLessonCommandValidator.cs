using FluentValidation;

namespace QuranSchool.Application.Features.Lessons.Create;

public class CreateLessonCommandValidator : AbstractValidator<CreateLessonCommand>
{
    public CreateLessonCommandValidator()
    {
        RuleFor(x => x.AllocationId).NotEmpty();
        RuleFor(x => x.Day).IsInEnum();
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime);
    }
}
