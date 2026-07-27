using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Clean.Sdk.Domain.Ports;
using Finance.Domain.Models;
using Finance.Domain.Services;

namespace Finance.Application.Features.CuentasContables
{
	[AplicacionHandler]
	internal sealed class RegistrarCuentaContableRequestHandler : Handler
	{
		private RegistrarCuentaContableService RegistrarCuentaContableService => _registrarCuentaContableService.Value;
		private readonly Lazy<RegistrarCuentaContableService> _registrarCuentaContableService;

		public RegistrarCuentaContableRequestHandler(Lazy<RegistrarCuentaContableService> registrarCuentaContableService, Lazy<ILoggerService> logger, IMapper mapper) : base(logger, mapper)
		{
			_registrarCuentaContableService = registrarCuentaContableService;
		}

		public async Task<CuentaContableDto> RegistrarCuentaContableAsync(CuentaContableDto solicitudCrearCuenta, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(solicitudCrearCuenta);

			var cuenta = Mapper.Map<CuentaContableDto, CuentaContable>(solicitudCrearCuenta);
			var cuentaRegistrada = await RegistrarCuentaContableService.RegistrarCuentaContableAsync(cuenta, cancellationToken);
			var resultadoCuenta = Mapper.Map<CuentaContable, CuentaContableDto>(cuentaRegistrada);
			return resultadoCuenta;
		}
	}
}