using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Tarjetas;

internal sealed class GuardarTarjetaCreditoCommandHandler : IRequestHandler<GuardarTarjetaCreditoCommand, TarjetaCreditoDto>
{
	private readonly ITarjetaCreditoService _tarjetaCreditoService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public GuardarTarjetaCreditoCommandHandler(ITarjetaCreditoService tarjetaCreditoService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_tarjetaCreditoService = tarjetaCreditoService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<TarjetaCreditoDto> Handle(GuardarTarjetaCreditoCommand command, CancellationToken cancellationToken)
	{
		await new TarjetaCreditoValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		var (cuenta, tarjeta) = await _tarjetaCreditoService.GuardarAsync(
			_usuarioActual.UserId, command.CuentaId, command.DiaCorte, command.DiaLimitePago, command.Cupo, command.TasaCompras, command.TasaAvances, cancellationToken);
		return TarjetaCreditoDto.Desde(cuenta, tarjeta, DateOnly.FromDateTime(_reloj.Today));
	}
}
