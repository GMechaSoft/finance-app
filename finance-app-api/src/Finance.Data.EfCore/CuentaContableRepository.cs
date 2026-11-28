using AutoMapper;
using Finance.Data.EfCore;
using Finance.Domain.Ports;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;

namespace Finance.Data.EfCore
{
	[Repository]
	internal sealed class CuentaContableRepository : EfRepository<CuentaContable, CuentaContableEntity, IContextoPrincipalEf>, ICuentaContableRepository
	{
		public CuentaContableRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, mapper, dateTimeProvider)
		{
		}
	}
}