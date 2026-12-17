using MediatR;

namespace Finance.Application.Features.Cards;

/// <summary>Deletes the card data of an account; the account stays.</summary>
public sealed record DeleteCreditCardCommand(Guid AccountId) : IRequest;
