using AutoMapper;
using Finance.Application.Features.Usuarios;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Services;
using FluentValidation;
using MediatR;

namespace Finance.Application.Features.CuentasContables
{
	internal sealed class RegistrarCuentaContableCommandHandler : IRequestHandler<RegistrarCuentaContableCommand, CuentaContableDto>
	{
		public IMapper Mapper { get; }

		public RegistrarCuentaContableService RegistrarCuentaContableService { get; }

		public RegistrarCuentaContableCommandHandler(RegistrarCuentaContableService registrarCuentaContableService, IMapper mapper)
		{
			RegistrarCuentaContableService = registrarCuentaContableService;
			Mapper = mapper;
		}

		public async Task<CuentaContableDto> Handle(RegistrarCuentaContableCommand crearCuentaContableCommand, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(crearCuentaContableCommand);

			var validador = new CuentaContableValidationRules();
			await validador.ValidateAsync(crearCuentaContableCommand, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR);
				options.ThrowOnFailures();
			}, cancellationToken);


			var cuenta = Mapper.Map<RegistrarCuentaContableCommand, CuentaContable>(crearCuentaContableCommand);
			var cuentaRegistrada = await RegistrarCuentaContableService.RegistrarCuentaContableAsync(cuenta, cancellationToken);
			var resultadoCuenta = Mapper.Map<CuentaContable, CuentaContableDto>(cuentaRegistrada);
			return resultadoCuenta;
		}
	}
}