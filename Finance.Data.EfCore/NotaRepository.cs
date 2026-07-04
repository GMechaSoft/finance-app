using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Finance.Data.EfCore;
using Finance.Data.EfCore.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;

namespace Finance.Data.EfCore
{
	[Repository]
	internal sealed class NotaRepository : EfRepository<NotaContable, NotaEntity, IContextoPrincipalEf>, INotaRepository
	{
		public NotaRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, mapper, dateTimeProvider)
		{
		}

		public async Task<List<NotaContable>> ObtenerPorCuentaIdAsync(int id)
		{
			throw new NotImplementedException();
			//return await base.Context.Notes.Where(n => n.CuentaId == id).ToListAsync();
		}
	}
}