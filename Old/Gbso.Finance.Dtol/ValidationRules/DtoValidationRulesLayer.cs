using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finance.Dtol.ValidationRules
{
	public static class DtoValidationRulesLayer
	{
		public static IServiceCollection AddDtoValidationRulesLayer(this IServiceCollection services)
		{
			services.AddSingleton<IValidator<PersonDto>, PersonDtoVr>();
			services.AddSingleton<IValidator<AcountDto>, AcountDtoVr>();
			services.AddSingleton<IValidator<NoteDto>, NoteDtoVr>();
			return services;
		}
	}
}
