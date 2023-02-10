using FluentValidation;
using Gbso.Finance.Cl;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll.ValidationRules
{
	internal class NoteVr : AbstractValidator<Note>
	{
		public NoteVr()
		{
			RuleSet(VrRuleSets.UPDATE, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty()
					.Must(n => n > 0);
			});

			RuleFor(n => n.Value)
				.NotEmpty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.Value)));
			RuleFor(n => n.type)
				.NotNull().WithMessage(n => string.Format(CommonResx.VrPropertyNull, nameof(n.type)));
			RuleFor(n => n.Comment)
				.NotEmpty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.Comment)));
			RuleFor(n=> n.AcountId)
				.NotEmpty().WithMessage(y => string.Format(CommonResx.VrPropertyEmpty, nameof(y.Id)));
		}
	}
}
