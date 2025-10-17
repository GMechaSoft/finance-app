using Clean.Sdk.Domain.Services;
using Gbso.Finanzas.Domain.Model;
using Gbso.Finanzas.Domain.Port.Repositoy;
using Microsoft.Extensions.Logging;

namespace Gbso.Finanzas.Domain.Servicios
{
	[Service]
	public sealed class RegistrarCuentaService : Service
	{
		private readonly ICuentaRepository CuentaRepository;

		public RegistrarCuentaService(ICuentaRepository cuentaRepository, ILogger<Service> logger)
			: base(logger)
		{
			CuentaRepository = cuentaRepository;
		}

		public async Task<Cuenta> RegistrarCuentaAsync(Cuenta cuenta, CancellationToken cancellationToken = default)
		{
			var cuentaRegistrada = await CuentaRepository.SaveAsync(cuenta, cancellationToken);
			await CuentaRepository.SaveChangesAsync(cancellationToken);
			return cuentaRegistrada;
		}
	}
}
