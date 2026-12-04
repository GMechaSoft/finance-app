using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class PersonaRepository : EfRepository<Persona, PersonaEntity, IContextoPrincipalEf>, IPersonaRepository
	{
		public PersonaRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, PersonaMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Persona?> ObtenerDelUsuarioAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			PersonaEntity? persona = await Context.Set<PersonaEntity>()
				.SingleOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId, cancellationToken);
			return persona is null ? null : Mapper.ToModel(persona);
		}

		public async Task<Persona[]> ListarDelUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
		{
			PersonaEntity[] personas = await Context.Set<PersonaEntity>()
				.AsNoTracking()
				.Where(p => p.UsuarioId == usuarioId)
				.OrderBy(p => p.PrimerApellido).ThenBy(p => p.Nombre)
				.ToArrayAsync(cancellationToken);
			return personas.Select(Mapper.ToModel).ToArray();
		}
	}
}
