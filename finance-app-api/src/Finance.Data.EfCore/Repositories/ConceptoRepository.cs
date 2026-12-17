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
	internal sealed class ConceptoRepository : EfRepository<Concepto, ConceptoEntity, IContextoPrincipalEf>, IConceptoRepository
	{
		public ConceptoRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, ConceptoMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Concepto?> ObtenerDelUsuarioAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			ConceptoEntity? entidad = await DelUsuario(usuarioId).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
			return entidad is null ? null : Mapper.ToModel(entidad);
		}

		public Task<Concepto[]> ListarDelUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
			=> ListarAsync(DelUsuario(usuarioId), cancellationToken);

		public Task<Concepto[]> ObtenerPorCategoriaIdAsync(Guid categoriaId, CancellationToken cancellationToken = default)
			=> ListarAsync(Context.Set<ConceptoEntity>().Where(x => x.CategoriaId == categoriaId), cancellationToken);

		public Task<bool> ExisteNombreAsync(Guid categoriaId, string nombre, Guid idExcluido, CancellationToken cancellationToken = default)
		{
			string buscado = nombre.ToLower();
			return Context.Set<ConceptoEntity>()
				.AnyAsync(x => x.CategoriaId == categoriaId && x.Id != idExcluido && x.Nombre.ToLower() == buscado, cancellationToken);
		}

		private IQueryable<ConceptoEntity> DelUsuario(Guid usuarioId)
			=> Context.Set<ConceptoEntity>().Where(x => Context.Set<CategoriaEntity>().Any(c => c.Id == x.CategoriaId && c.UsuarioId == usuarioId));

		private async Task<Concepto[]> ListarAsync(IQueryable<ConceptoEntity> consulta, CancellationToken cancellationToken)
		{
			ConceptoEntity[] entidades = await consulta.AsNoTracking().OrderBy(x => x.Nombre).ToArrayAsync(cancellationToken);
			return entidades.Select(Mapper.ToModel).ToArray();
		}
	}
}
