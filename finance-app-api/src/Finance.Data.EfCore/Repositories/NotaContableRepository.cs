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

		public async Task<List<NotaContable>> ObtenerPorCuentaIdAsync(Guid cuentaId, CancellationToken cancellationToken = default)
		{
			List<NotaContableEntity> notas = await Context.Set<NotaContableEntity>()
				.AsNoTracking()
				.Where(nota => nota.CuentaId == cuentaId)
				.ToListAsync(cancellationToken);
			return notas.Select(Mapper.ToModel).ToList();
		}
	}
}
