using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Data.EfCore;
using Gbso.Finanzas.Data.EfCore.Entidades;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Dal
{
	internal sealed class PersonaRepository : EfRepository<Persona, PersonaEntity, IContextoPrincipalEf>, IPersonaRepository
	{
		public PersonaRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, mapper, dateTimeProvider)
		{
		}
	}
}
