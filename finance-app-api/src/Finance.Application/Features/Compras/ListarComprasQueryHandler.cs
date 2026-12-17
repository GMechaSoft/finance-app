using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Compras;

internal sealed class ListarComprasQueryHandler : IRequestHandler<ListarComprasQuery, CompraDto[]>
{
	private readonly ICompraTarjetaService _compraTarjetaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IDateTimeProvider _reloj;

	public ListarComprasQueryHandler(ICompraTarjetaService compraTarjetaService, ICurrentUserProvider usuarioActual, IDateTimeProvider reloj)
	{
		_compraTarjetaService = compraTarjetaService;
		_usuarioActual = usuarioActual;
		_reloj = reloj;
	}

	public async Task<CompraDto[]> Handle(ListarComprasQuery query, CancellationToken cancellationToken)
	{
		DateOnly hoy = DateOnly.FromDateTime(_reloj.Today);
		CompraTarjeta[] compras = await _compraTarjetaService.ListarAsync(_usuarioActual.UserId, query.CuentaId, cancellationToken);
		return compras.Select(compra => CompraDto.Desde(compra, hoy)).ToArray();
	}
}
