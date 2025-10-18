using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Data.EfCore;
using Gbso.Finanzas.Data.EfCore.Entidades;
using Gbso.Finanzas.Domain.Modelo;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Dal
{
	[Repository]
	internal sealed class NotaRepository : EfRepository<Nota, NotaEntity, IContextoPrincipalEf>, INotaRepository
	{
		public NotaRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, mapper, dateTimeProvider)
		{
		}

		public async Task<List<Nota>> ObtenerPorCuentaIdAzync(int id)
		{
			throw new NotImplementedException();
			//return await base.Context.Notes.Where(n => n.CuentaId == id).ToListAsync();
		}
	}
}