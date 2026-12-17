using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Extractos;

internal sealed class ObtenerExtractoQueryHandler : IRequestHandler<ObtenerExtractoQuery, ExtractoDto>
{
	private readonly IExtractoTarjetaService _extractoTarjetaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public ObtenerExtractoQueryHandler(IExtractoTarjetaService extractoTarjetaService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_extractoTarjetaService = extractoTarjetaService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<ExtractoDto> Handle(ObtenerExtractoQuery query, CancellationToken cancellationToken)
	{
		DateOnly hoy = DateOnly.FromDateTime(_reloj.Today);
		return ExtractoDto.Desde(await _extractoTarjetaService.ObtenerAsync(_usuarioActual.UserId, query.CuentaId, query.Fecha, hoy, cancellationToken), hoy);
	}
}
