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
	internal sealed class CuentaContableRepository : EfRepository<CuentaContable, CuentaContableEntity, IContextoPrincipalEf>, ICuentaContableRepository
	{
		public CuentaContableRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, CuentaContableMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<CuentaContable[]> ObtenerPorPersonaIdAsync(Guid personaId, CancellationToken cancellationToken = default)
		{
			CuentaContableEntity[] cuentas = await Context.Set<CuentaContableEntity>()
				.AsNoTracking()
				.Where(cuenta => cuenta.PersonaId == personaId)
				.OrderBy(cuenta => cuenta.Nombre)
				.ToArrayAsync(cancellationToken);
			return cuentas.Select(Mapper.ToModel).ToArray();
		}

		public Task<bool> ExistenPorPersonaIdAsync(Guid personaId, CancellationToken cancellationToken = default)
			=> Context.Set<CuentaContableEntity>().AnyAsync(cuenta => cuenta.PersonaId == personaId, cancellationToken);

		public async Task<CuentaContable?> ObtenerDelUsuarioAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			CuentaContableEntity? cuenta = await DelUsuario(Context.Set<CuentaContableEntity>(), usuarioId)
				.SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
			return cuenta is null ? null : Mapper.ToModel(cuenta);
		}

		public async Task<CuentaContable[]> ListarDelUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
		{
			CuentaContableEntity[] cuentas = await DelUsuario(Context.Set<CuentaContableEntity>().AsNoTracking(), usuarioId)
				.OrderBy(cuenta => cuenta.Nombre)
				.ToArrayAsync(cancellationToken);
			return cuentas.Select(Mapper.ToModel).ToArray();
		}

		/// <summary>Accounts whose person belongs to the user.</summary>
		private IQueryable<CuentaContableEntity> DelUsuario(IQueryable<CuentaContableEntity> cuentas, Guid usuarioId)
			=> cuentas.Where(cuenta => Context.Set<PersonaEntity>().Any(p => p.Id == cuenta.PersonaId && p.UsuarioId == usuarioId));
	}
}
