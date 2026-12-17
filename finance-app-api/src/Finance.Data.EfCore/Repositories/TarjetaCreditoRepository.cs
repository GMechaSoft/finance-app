using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class TarjetaCreditoRepository : EfRepository<TarjetaCredito, TarjetaCreditoEntity, IContextoPrincipalEf>, ITarjetaCreditoRepository
	{
		public TarjetaCreditoRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, TarjetaCreditoMapper.Instance, dateTimeProvider)
		{
		}
	}
}
