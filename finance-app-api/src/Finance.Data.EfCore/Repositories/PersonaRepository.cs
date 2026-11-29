using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class PersonaRepository : EfRepository<Persona, PersonaEntity, IContextoPrincipalEf>, IPersonaRepository
	{
		public PersonaRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, PersonaMapper.Instance, dateTimeProvider)
		{
		}
	}
}
