using FluentValidation;
using Gbso.Finance.Cl;

namespace Gbso.Finance.Dtol.ValidationRules
{
	public class PersonDtoVr : AbstractValidator<PersonDto>
	{
		public PersonDtoVr()
		{
			RuleFor(c => c.Name)
				.NotNull().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.Name)))
				.NotEmpty().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.Name)));
			RuleFor(c => c.SecondName)
				.NotNull().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.SecondName)))
				.NotEmpty().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.SecondName)));
			RuleFor(c => c.SurName)
				.NotNull().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.SurName)))
				.NotEmpty().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.SurName)));
			RuleFor(c => c.SecondSurName)
				.NotNull().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.SecondSurName)))
				.NotEmpty().WithMessage(x => string.Format(CommonResx.VrPropertyNull, nameof(x.SecondSurName)));
		}
	}
}
