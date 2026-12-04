using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.CuentasContables;

internal sealed class ActualizarCuentaContableCommandHandler : IRequestHandler<ActualizarCuentaContableCommand, CuentaContableDto>
{
	private readonly ICuentaContableService _cuentaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ActualizarCuentaContableCommandHandler(ICuentaContableService cuentaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_cuentaContableService = cuentaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CuentaContableDto> Handle(ActualizarCuentaContableCommand command, CancellationToken cancellationToken)
	{
		await new CuentaContableValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_MODIFICAR, cancellationToken);

		CuentaContable actualizada = await _cuentaContableService.ActualizarAsync(
			_usuarioActual.UserId, command.Id, command.Nombre, command.Tipo, command.Moneda, command.IdEntidadFinanciera, command.FechaCorte, command.Observacion, cancellationToken);
		return _mapper.Map<CuentaContableDto>(actualizada);
	}
}
