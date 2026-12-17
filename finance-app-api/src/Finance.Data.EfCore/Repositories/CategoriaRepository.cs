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
	internal sealed class CategoriaRepository : EfRepository<Categoria, CategoriaEntity, IContextoPrincipalEf>, ICategoriaRepository
	{
		public CategoriaRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, CategoriaMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Categoria?> ObtenerDelUsuarioAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			CategoriaEntity? entidad = await DelUsuario(usuarioId).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
			return entidad is null ? null : Mapper.ToModel(entidad);
		}

		public Task<Categoria[]> ListarDelUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
			=> ListarAsync(DelUsuario(usuarioId), cancellationToken);

		public Task<bool> ExisteNombreAsync(Guid usuarioId, string nombre, Guid idExcluido, CancellationToken cancellationToken = default)
		{
			string buscado = nombre.ToLower();
			return Context.Set<CategoriaEntity>()
				.AnyAsync(x => x.UsuarioId == usuarioId && x.Id != idExcluido && x.Nombre.ToLower() == buscado, cancellationToken);
		}

		private IQueryable<CategoriaEntity> DelUsuario(Guid usuarioId)
			=> Context.Set<CategoriaEntity>().Where(x => x.UsuarioId == usuarioId);

		private async Task<Categoria[]> ListarAsync(IQueryable<CategoriaEntity> consulta, CancellationToken cancellationToken)
		{
			CategoriaEntity[] entidades = await consulta.AsNoTracking().OrderBy(x => x.Nombre).ToArrayAsync(cancellationToken);
			return entidades.Select(Mapper.ToModel).ToArray();
		}
	}
}
