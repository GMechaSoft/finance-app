using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Data.EfCore.Entidades;
using Gbso.Finanzas.Domain.Model;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Data.EfCore
{
	internal sealed class CuentaContableRepository : EfRepository<CuentaContable, CuentaContableEntity, IContextoPrincipalEf>, ICuentaContableRepository
	{
		public CuentaContableRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, mapper, dateTimeProvider)
		{
		}
	}
}