using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Extractos;

internal sealed class RegistrarInteresesCommandHandler : IRequestHandler<RegistrarInteresesCommand, ExtractoDto>
{
	private readonly IExtractoTarjetaService _extractoTarjetaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public RegistrarInteresesCommandHandler(IExtractoTarjetaService extractoTarjetaService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_extractoTarjetaService = extractoTarjetaService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<ExtractoDto> Handle(RegistrarInteresesCommand command, CancellationToken cancellationToken)
	{
		DateOnly hoy = DateOnly.FromDateTime(_reloj.Today);
		return ExtractoDto.Desde(await _extractoTarjetaService.RegistrarInteresesAsync(_usuarioActual.UserId, command.CuentaId, command.Fecha, hoy, cancellationToken), hoy);
	}
}
