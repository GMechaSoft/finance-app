using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Resources;
using FluentValidation;

namespace Finance.Application.Features.ScheduledMovements
{
	/// <summary>The month, when it is given, is a real month in <c>yyyy-MM</c>.</summary>
	internal class ListScheduledMovementsQueryValidationRules : AbstractValidator<ListScheduledMovementsQuery>
	{
		public ListScheduledMovementsQueryValidationRules()
		{
			RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
			{
				RuleFor(x => x.FirstDayOfMonth)
					.NotNull().When(x => x.Month is not null)
					.WithMessage(x => string.Format(ApplicationValidationMessages.InvalidFormat, FieldLabels.Month));
			});
		}
	}
}
