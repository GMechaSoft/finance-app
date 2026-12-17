using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Transfers;

/// <summary>First validation of a transfer, with the same limits as <see cref="Note"/>.</summary>
internal class TransferValidationRules : AbstractValidator<TransferCommand>
{
	public TransferValidationRules()
	{
		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x.SourceAccountId)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.SourceAccountId));
			RuleFor(x => x.DestinationAccountId)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.DestinationAccountId));
			RuleFor(x => x.Amount)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Amount))
				.GreaterThan(0).WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Amount, 0));
			RuleFor(x => x.Date)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Date));
			RuleFor(x => x.Comment)
				.MaximumLength(Note.CommentMaxLength)
				.WithMessage(x => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Comment, Note.CommentMaxLength));
		});
	}
}
