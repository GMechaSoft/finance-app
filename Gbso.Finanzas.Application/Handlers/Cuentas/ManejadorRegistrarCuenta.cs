using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Model;
using Gbso.Finanzas.Domain.Servicios;
using Microsoft.Extensions.Logging;

namespace Gbso.Finanzas.Application.Handlers.Cuentas
{
	[AplicacionHandler]
	internal sealed class ManejadorRegistrarCuenta : Handler
	{
		private RegistrarCuentaService RegistrarCuentaService => _registrarCuentaService.Value;
		private readonly Lazy<RegistrarCuentaService> _registrarCuentaService;

		public ManejadorRegistrarCuenta(Lazy<RegistrarCuentaService> registrarCuentaService, ILogger<Handler> logger, IMapper mapper) : base(logger, mapper)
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
