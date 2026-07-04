using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Finance.Data.EfCore;
using Finance.Data.EfCore.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;

namespace Finance.Data.EfCore
{
	internal sealed class PersonaRepository : EfRepository<Persona, PersonaEntity, IContextoPrincipalEf>, IPersonaRepository
	{
		public PersonaRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, mapper, dateTimeProvider)
		{
		}
	}
}
