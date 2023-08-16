using FluentValidation;
using Gbso.Finance.Cl;
using Gbso.Finance.Mol;

namespace Gbso.Finance.Bll.ValidationRules
{
	internal class PersonVr : AbstractValidator<Person>
	{
		public PersonVr()
		{
			RuleSet(VrRuleSets.UPDATE, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty()
					.Must(n => n > 0);
			});
			
			RuleFor(n => n.Name)
				.NotEmpty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.Name)));
			RuleFor(n => n.SecondName)
				.Must(n => n != null && n == string.Empty).WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.SecondName)));
			RuleFor(n => n.SurName)
				.NotEmpty().WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.SurName)));
			RuleFor(n => n.SecondSurName)
				.Must(n => n != null && n == string.Empty).WithMessage(n => string.Format(CommonResx.VrPropertyEmpty, nameof(n.SecondSurName)));
		}
	}
}
