using FluentValidation;
using Gbso.Finance.Cl;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll.ValidationRules
{
	internal class AcountVr : AbstractValidator<Acount>
	{
		public AcountVr()
		{
			RuleSet(VrRuleSets.UPDATE, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty()
					.Must(n => n > 0);
			});

			RuleFor(n => n.Type)
				.NotNull().WithMessage(n => string.Format(CommonResx.VrPropertyNull, nameof(n.Type)));
			RuleFor(n => n.StartingAmount)
				.NotEmpty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.StartingAmount)));
			RuleFor(n => n.PersonId)
				.Empty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.PersonId)));
			RuleFor(n => n.PersonId)
				.Empty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.PersonId)));
		}
	}
}
