using MediatR;

namespace Finance.Application.Features.Tarjetas;

/// <summary>Gets the card data of an account, or <see langword="null"/> if it has not been stored.</summary>
public sealed record ObtenerTarjetaCreditoQuery(Guid CuentaId) : IRequest<TarjetaCreditoDto?>;
