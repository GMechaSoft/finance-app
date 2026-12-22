using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Resources;
using FluentValidation;

namespace Finance.Application.Features.Prepayments;

/// <summary>First validation of an early payment, with the same limits as <see cref="Note"/>.</summary>
internal class PrepaymentValidationRules : AbstractValidator<PrepaymentInput>
{
	public PrepaymentValidationRules()
	{
		RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
		{
			RuleFor(x => x.Amount)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Amount))
				.GreaterThan(0).WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Amount, 0));
			RuleFor(x => x.Date)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Date));
		});
	}
}

/// <summary>What storing an early payment needs, besides what <see cref="PrepaymentValidationRules"/> checks.</summary>
internal class RegisterPrepaymentValidationRules : AbstractValidator<RegisterPrepaymentCommand>
{
	public RegisterPrepaymentValidationRules()
	{
		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x.Effect)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.PrepaymentEffect));
			RuleFor(x => x.Comment)
				.MaximumLength(Note.CommentMaxLength)
				.WithMessage(x => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Comment, Note.CommentMaxLength));
		});
	}
}
