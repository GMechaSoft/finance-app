using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Tarjetas;

internal sealed class ObtenerTarjetaCreditoQueryHandler : IRequestHandler<ObtenerTarjetaCreditoQuery, TarjetaCreditoDto?>
{
	private readonly ITarjetaCreditoService _tarjetaCreditoService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public ObtenerTarjetaCreditoQueryHandler(ITarjetaCreditoService tarjetaCreditoService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_tarjetaCreditoService = tarjetaCreditoService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<TarjetaCreditoDto?> Handle(ObtenerTarjetaCreditoQuery query, CancellationToken cancellationToken)
	{
		var (cuenta, tarjeta) = await _tarjetaCreditoService.ObtenerAsync(_usuarioActual.UserId, query.CuentaId, cancellationToken);
		return tarjeta is null ? null : TarjetaCreditoDto.Desde(cuenta, tarjeta, DateOnly.FromDateTime(_reloj.Today));
	}
}
