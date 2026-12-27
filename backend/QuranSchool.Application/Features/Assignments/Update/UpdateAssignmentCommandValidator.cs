using FluentValidation;
using QuranSchool.Application.Common;

namespace QuranSchool.Application.Features.Assignments.Update;

public class UpdateAssignmentCommandValidator : AbstractValidator<UpdateAssignmentCommand>
{
    public UpdateAssignmentCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MustBeWrittenText();
        RuleFor(x => x.DescriptionFormat).MustBeTextFormat();
        RuleFor(x => x.FileIds).MustNotHaveTooManyFiles();

        // It may be in the past: a teacher can correct homework that is already over.
        RuleFor(x => x.DueDate).NotEmpty();
    }
}
