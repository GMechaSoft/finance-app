using Clean.Sdk.Domain.Services;
using Clean.Sdk.Domain.Ports;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;

namespace Finance.Domain.Services
{
	[Service]
	public sealed class RegistrarCuentaContableService : Service
	{
		private readonly ICuentaContableRepository _cuentaContableRepository;

		public RegistrarCuentaContableService(ICuentaContableRepository cuentaContableRepository, ILoggerService logger)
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