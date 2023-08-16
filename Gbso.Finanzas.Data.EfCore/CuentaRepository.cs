using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Data.EfCore
{
	internal sealed class CuentaRepository : EfRepository<Cuenta, IContextoPrincipalEf>, ICuentaRepository
	{
		public CuentaRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, dateTimeProvider)
		{
		}
	}
}