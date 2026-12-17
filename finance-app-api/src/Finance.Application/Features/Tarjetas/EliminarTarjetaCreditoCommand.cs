using MediatR;

namespace Finance.Application.Features.Tarjetas;

/// <summary>Deletes the card data of an account; the account stays.</summary>
public sealed record EliminarTarjetaCreditoCommand(Guid CuentaId) : IRequest;
