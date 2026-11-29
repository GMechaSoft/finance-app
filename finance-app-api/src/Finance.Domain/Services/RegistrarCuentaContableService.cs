using Finance.Domain.Services;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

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
