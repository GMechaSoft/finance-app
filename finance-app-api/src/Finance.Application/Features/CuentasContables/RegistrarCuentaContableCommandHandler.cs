using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.CuentasContables;

internal sealed class RegistrarCuentaContableCommandHandler : IRequestHandler<RegistrarCuentaContableCommand, CuentaContableDto>
{
	private readonly ICuentaContableService _cuentaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public RegistrarCuentaContableCommandHandler(ICuentaContableService cuentaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_cuentaContableService = cuentaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CuentaContableDto> Handle(RegistrarCuentaContableCommand command, CancellationToken cancellationToken)
	{
		await new CuentaContableValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		CuentaContable cuenta = _mapper.Map<RegistrarCuentaContableCommand, CuentaContable>(command);
		CuentaContable registrada = await _cuentaContableService.RegistrarAsync(_usuarioActual.UserId, cuenta, cancellationToken);
		return _mapper.Map<CuentaContableDto>(registrada);
	}
}
