using AutoMapper;
using Finance.Data.EfCore;
using Finance.Domain.Ports;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;

namespace Finance.Data.EfCore
{
	[Repository]
	internal sealed class NotaContableRepository : EfRepository<NotaContable, NotaContableEntity, IContextoPrincipalEf>, INotaContableRepository
	{
		public NotaContableRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, mapper, dateTimeProvider)
		{
		}

		public async Task<List<NotaContable>> ObtenerPorCuentaIdAsync(int id)
		{
			throw new NotImplementedException();
			//return await base.Context.Notes.Where(n => n.CuentaId == id).ToListAsync();
		}
	}
}