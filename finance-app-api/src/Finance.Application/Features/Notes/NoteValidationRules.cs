using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Notes
{
	/// <summary>
	/// First validation of a note, with the same limits as <see cref="Note"/>.
	/// The comment is optional.
	/// </summary>
	internal class NoteValidationRules : AbstractValidator<NoteInput>
	{
		public NoteValidationRules()
		{
			RuleSet(ValidationRuleSets.ID_ONLY, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty().WithMessage(n => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
			});

			RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
			{
				RuleFor(n => n.Amount)
					.NotNull().WithMessage(n => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Amount))
					.GreaterThan(0).WithMessage(n => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Amount, 0));
				RuleFor(n => n.Type)
					.NotNull().WithMessage(n => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Type))
					.IsInEnum().WithMessage(n => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.Type));
				// NotEmpty rejects both a missing date and DateOnly.MinValue.
				RuleFor(n => n.Date)
					.NotEmpty().WithMessage(n => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Date));
				RuleFor(n => n.Comment)
					.MaximumLength(Note.CommentMaxLength)
					.WithMessage(n => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Comment, Note.CommentMaxLength));
			});

			RuleSet(ValidationRuleSets.FOR_CREATE, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
				RuleFor(n => n.AccountId)
					.NotEmpty().WithMessage(n => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.AccountId));
			});

			// Same as Note.Update: the account does not change.
			RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			});
		}
	}
}
