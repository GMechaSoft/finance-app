using Clean.Sdk.Domain.Services;
using Gbso.Finanzas.Domain.Model;
using Gbso.Finanzas.Domain.Port.Repositoy;
using Microsoft.Extensions.Logging;

namespace Gbso.Finanzas.Domain.Servicios
{
	[Service]
	public sealed class RegistrarCuentaContableService : Service
	{
		private readonly ICuentaContableRepository _cuentaContableRepository;

		public RegistrarCuentaContableService(ICuentaContableRepository cuentaContableRepository, ILogger<Service> logger)
			: base(logger)
		{
			_cuentaContableRepository = cuentaContableRepository;
		}

		public async Task<CuentaContable> RegistrarCuentaContableAsync(CuentaContable cuenta, CancellationToken cancellationToken = default)
		{
			var cuentaRegistrada = await _cuentaContableRepository.SaveAsync(cuenta, cancellationToken);
			await _cuentaContableRepository.SaveChangesAsync(cancellationToken);
			return cuentaRegistrada;
		}
	}
}