using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Accounts;

/// <summary>
/// First validation of an account, with the same limits as <see cref="Account"/>.
/// Every rule is inside a RuleSet: the handler validates with <c>IncludeRuleSets</c>,
/// and FluentValidation does not run the rules outside the requested RuleSets.
/// </summary>
internal class AccountValidationRules : AbstractValidator<AccountInput>
{
	public AccountValidationRules()
	{
		RuleSet(ValidationRuleSets.ID_ONLY, () =>
		{
			RuleFor(n => n.Id)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
		});

		RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
		{
			RuleFor(n => n.Name)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Name))
				.Length(Account.NameMinLength, Account.NameMaxLength)
				.WithMessage(_ => string.Format(ApplicationValidationMessages.NameRange, Account.NameMinLength, Account.NameMaxLength));

			RuleFor(n => n.Type)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Type))
				.IsInEnum().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.Type));

			RuleFor(n => n.Currency)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Currency))
				.IsInEnum().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.Currency));

			RuleFor(n => n.FinancialInstitutionId)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.FinancialInstitutionId));

			// NotEmpty rejects both a missing date and DateOnly.MinValue.
			RuleFor(n => n.CutoffDate)
				.NotEmpty()
				.WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.CutoffDate));

			RuleFor(n => n.Remarks)
				.MaximumLength(Account.RemarksMaxLength)
				.WithMessage(x => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Remarks, Account.RemarksMaxLength));
		});

		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			RuleFor(n => n.PersonId)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.PersonId));
			// Only the opening balance: afterwards it changes through the notes. A liability (credit, debt)
			// may open with a negative balance: what is owed. The sign is only checked once the type is known.
			RuleFor(n => n.Balance)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Balance));
			RuleFor(n => n.Balance)
				.GreaterThanOrEqualTo(Account.MinBalance)
				.When(n => n.Type is { } type && Enum.IsDefined(type) && !type.AllowsNegativeBalance())
				.WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThanOrEqualTo, FieldLabels.Balance, Account.MinBalance));
		});

		// Same as Account.Update: neither the owner nor the balance change.
		RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
		});
	}
}
