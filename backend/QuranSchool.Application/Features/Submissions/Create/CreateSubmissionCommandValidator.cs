using FluentValidation;
using QuranSchool.Application.Common;

namespace QuranSchool.Application.Features.Submissions.Create;

public class CreateSubmissionCommandValidator : AbstractValidator<CreateSubmissionCommand>
{
    public CreateSubmissionCommandValidator()
    {
        RuleFor(x => x.AssignmentId).NotEmpty();
        RuleFor(x => x.AnswerTitle).MaximumLength(200);
        RuleFor(x => x.AnswerText).MustBeWrittenText();
        RuleFor(x => x.AnswerFormat).MustBeTextFormat();
        RuleFor(x => x.FileIds).MustNotHaveTooManyFiles();
    }
}
