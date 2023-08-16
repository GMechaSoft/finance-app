using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Data.EfCore;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Port.Repositoy;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Dal
{
	[Repository]
	internal sealed class NotaRepository : EfRepository<Nota, IContextoPrincipalEf>, INotaRepository
	{
		public NotaRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, dateTimeProvider)
		{
		}

		public async Task<List<Nota>> ObtenerPorCuentaIdAzync(int id)
		{
			return await base.Context.Notes.Where(n => n.CuentaId == id).ToListAsync();
		}
	}
}