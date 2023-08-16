using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Data.EfCore;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Dal
{
	internal sealed class PersonaRepository : EfRepository<Persona, IContextoPrincipalEf>, IPersonaRepository
	{
		public PersonaRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, dateTimeProvider)
		{

		}
	}
}
