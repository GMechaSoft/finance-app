using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Resources;
using FluentValidation;

namespace Finance.Application.Features.ScheduledMovements
{
	/// <summary>
	/// First validation of a scheduled movement, with the same limits as <see cref="ScheduledMovement"/>. The accounts,
	/// comment, category and concept are optional; the domain checks how the kind and the accounts fit together.
	/// </summary>
	internal class ScheduledMovementValidationRules : AbstractValidator<ScheduledMovementInput>
	{
		public ScheduledMovementValidationRules()
		{
			RuleSet(ValidationRuleSets.ID_ONLY, () =>
			{
				RuleFor(x => x.Id)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
			});

			RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
			{
				RuleFor(x => x.Kind)
					.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Type))
					.IsInEnum().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.Type));
				// NotEmpty rejects both a missing date and DateOnly.MinValue.
				RuleFor(x => x.Date)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Date));
				RuleFor(x => x.Amount)
					.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Amount))
					.GreaterThan(0).WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Amount, 0));
				RuleFor(x => x.IsEstimate)
					.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.IsEstimate));
				RuleFor(x => x.IsPreviousMonth)
					.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.IsPreviousMonth));
				RuleFor(x => x.Comment)
					.MaximumLength(ScheduledMovement.CommentMaxLength)
					.WithMessage(x => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Comment, ScheduledMovement.CommentMaxLength));
			});

			RuleSet(ValidationRuleSets.FOR_CREATE, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			});

			// Same as ScheduledMovement.Update: every value is editable while it is pending.
			RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			});
		}
	}
}
