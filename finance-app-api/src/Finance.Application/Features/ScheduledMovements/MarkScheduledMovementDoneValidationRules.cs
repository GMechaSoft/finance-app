using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Resources;
using FluentValidation;

namespace Finance.Application.Features.ScheduledMovements
{
	/// <summary>
	/// First validation of the real values of a plan. Which accounts are required depends on its kind, which only the
	/// domain knows.
	/// </summary>
	internal class MarkScheduledMovementDoneValidationRules : AbstractValidator<MarkScheduledMovementDoneCommand>
	{
		public MarkScheduledMovementDoneValidationRules()
		{
			RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
			{
				RuleFor(x => x.Id)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
				RuleFor(x => x.Amount)
					.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Amount))
					.GreaterThan(0).WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Amount, 0));
				// NotEmpty rejects both a missing date and DateOnly.MinValue.
				RuleFor(x => x.Date)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Date));
			});
		}
	}
}
