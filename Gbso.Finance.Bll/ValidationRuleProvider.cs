using FluentValidation;
using Gbso.Finance.Bll.ValidationRules;
using Gbso.Finance.Mol;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finance.Bll
{
    public static class ValidationRuleProvider
    {
        public static IServiceCollection AddBllValidationRulesLayer(this IServiceCollection services)
        {
            services.AddSingleton<IValidator<Person>, PersonVr>();
            services.AddSingleton<IValidator<Acount>, AcountVr>();
            services.AddSingleton<IValidator<Note>, NoteVr>();
            return services;
        }
    }
}
