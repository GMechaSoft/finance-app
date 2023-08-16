using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Servicios;

namespace Gbso.Finanzas.Application.Handlers.Cuentas
{
	[AplicacionHandler]
	internal sealed class ManejadorRegistrarCuenta : BaseHandler
	{
		private RegistrarCuentaService RegistrarCuentaService => _registrarCuentaService.Value;
		private readonly Lazy<RegistrarCuentaService> _registrarCuentaService;

		public ManejadorRegistrarCuenta(IServiceProvider serviceProvider, Lazy<RegistrarCuentaService> registrarCuentaService) : base(serviceProvider)
		{
			_registrarCuentaService = registrarCuentaService;
		}
		public async Task<CuentaDto> RegistrarCuentaAsync(CuentaDto solicitudCrearCuenta, CancellationToken cancellationToken = default)
		{
			var cuenta = Mapper.Map<CuentaDto, Cuenta>(solicitudCrearCuenta);
			var cuentaRegistrada = await RegistrarCuentaService.RegistrarCuentaAsync(cuenta, cancellationToken);
			var ResultadoCuenta = Mapper.Map<Cuenta, CuentaDto>(cuentaRegistrada);
			return ResultadoCuenta;
		}
	}
}
