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
	internal sealed class NotaContableRepository : EfRepository<NotaContable, NotaContableEntity, IContextoPrincipalEf>, INotaContableRepository
	{
		public NotaContableRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, NotaContableMapper.Instance, dateTimeProvider)
		{
		}

		public Task<NotaContable[]> ObtenerPorCuentaIdAsync(Guid cuentaId, CancellationToken cancellationToken = default)
			=> ListarAsync(Context.Set<NotaContableEntity>().Where(nota => nota.CuentaId == cuentaId), cancellationToken);

		public Task<bool> ExistenPorCuentaIdAsync(Guid cuentaId, CancellationToken cancellationToken = default)
			=> Context.Set<NotaContableEntity>().AnyAsync(nota => nota.CuentaId == cuentaId, cancellationToken);

		public Task<bool> ExistenPorCategoriaIdAsync(Guid categoriaId, CancellationToken cancellationToken = default)
			=> Context.Set<NotaContableEntity>().AnyAsync(nota => nota.CategoriaId == categoriaId, cancellationToken);

		public Task<bool> ExistenPorConceptoIdAsync(Guid conceptoId, CancellationToken cancellationToken = default)
			=> Context.Set<NotaContableEntity>().AnyAsync(nota => nota.ConceptoId == conceptoId, cancellationToken);

		public async Task<NotaContable?> ObtenerContraparteAsync(Guid transferenciaId, Guid notaId, CancellationToken cancellationToken = default)
		{
			// Tracked: the service updates or deletes it next.
			NotaContableEntity? nota = await Context.Set<NotaContableEntity>()
				.SingleOrDefaultAsync(n => n.TransferenciaId == transferenciaId && n.Id != notaId, cancellationToken);
			return nota is null ? null : Mapper.ToModel(nota);
		}

		public async Task<decimal> SumarMovimientosAsync(Guid cuentaId, CancellationToken cancellationToken = default)
			// Same sign rule as NotaContable.ValorConSigno, computed by the database. Sum over no rows is 0.
			=> await Context.Set<NotaContableEntity>()
				.Where(nota => nota.CuentaId == cuentaId)
				.SumAsync(nota => nota.Tipo == TipoNota.Credito ? nota.Valor : -nota.Valor, cancellationToken);

		public async Task<NotaContable?> ObtenerDelUsuarioAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync or DeleteByIdAsync finds the entity without another query.
			NotaContableEntity? nota = await DelUsuario(usuarioId).SingleOrDefaultAsync(n => n.Id == id, cancellationToken);
			return nota is null ? null : Mapper.ToModel(nota);
		}

		public Task<NotaContable[]> ListarDelUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
			=> ListarAsync(DelUsuario(usuarioId), cancellationToken);

		/// <summary>Notes whose account belongs to a person of the user.</summary>
		private IQueryable<NotaContableEntity> DelUsuario(Guid usuarioId)
			=> from nota in Context.Set<NotaContableEntity>()
			   join cuenta in Context.Set<CuentaContableEntity>() on nota.CuentaId equals cuenta.Id
			   join persona in Context.Set<PersonaEntity>() on cuenta.PersonaId equals persona.Id
			   where persona.UsuarioId == usuarioId
			   select nota;

		/// <summary>Newest first; the id (sequential) breaks ties between notes of the same day.</summary>
		private async Task<NotaContable[]> ListarAsync(IQueryable<NotaContableEntity> notas, CancellationToken cancellationToken)
		{
			NotaContableEntity[] entidades = await notas
				.AsNoTracking()
				.OrderByDescending(nota => nota.Fecha).ThenByDescending(nota => nota.Id)
				.ToArrayAsync(cancellationToken);
			return entidades.Select(Mapper.ToModel).ToArray();
		}
	}
}
