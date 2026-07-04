using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Clean.Sdk.Domain.Ports;
using Finance.Application.Dtos;
using Finance.Domain.Models;
using Finance.Domain.Services;

namespace Finance.Application.Handlers.CuentasContables
{
	[AplicacionHandler]
	internal sealed class RegistrarCuentaContableHandler : Handler
	{
		private RegistrarCuentaContableService RegistrarCuentaContableService => _registrarCuentaContableService.Value;
		private readonly Lazy<RegistrarCuentaContableService> _registrarCuentaContableService;

		public RegistrarCuentaContableHandler(Lazy<RegistrarCuentaContableService> registrarCuentaContableService, Lazy<ILoggerService> logger, IMapper mapper) : base(logger, mapper)
		{
			_registrarCuentaContableService = registrarCuentaContableService;
		}

		public async Task<CuentaDto> RegistrarCuentaContableAsync(CuentaDto solicitudCrearCuenta, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(solicitudCrearCuenta);

			var cuenta = Mapper.Map<CuentaDto, CuentaContable>(solicitudCrearCuenta);
			var cuentaRegistrada = await RegistrarCuentaContableService.RegistrarCuentaContableAsync(cuenta, cancellationToken);
			var resultadoCuenta = Mapper.Map<CuentaContable, CuentaDto>(cuentaRegistrada);
			return resultadoCuenta;
		}
	}
}