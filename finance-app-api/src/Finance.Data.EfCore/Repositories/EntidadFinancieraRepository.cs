using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class EntidadFinancieraRepository : IEntidadFinancieraRepository
	{
		private readonly IContextoPrincipalEf _context;

		public EntidadFinancieraRepository(IContextoPrincipalEf context)
		{
			_context = context;
		}

		public async Task<EntidadFinanciera[]> ListarAsync(CancellationToken cancellationToken = default)
		{
			EntidadFinancieraEntity[] entidades = await _context.Set<EntidadFinancieraEntity>()
				.AsNoTracking()
				.OrderBy(entidad => entidad.Tipo).ThenBy(entidad => entidad.Nombre)
				.ToArrayAsync(cancellationToken);
			return entidades.Select(EntidadFinancieraMapper.Instance.ToModel).ToArray();
		}

		public async Task<EntidadFinanciera?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
		{
			EntidadFinancieraEntity? entidad = await _context.Set<EntidadFinancieraEntity>()
				.AsNoTracking()
				.SingleOrDefaultAsync(e => e.Id == id, cancellationToken);
			return entidad is null ? null : EntidadFinancieraMapper.Instance.ToModel(entidad);
		}
	}
}
