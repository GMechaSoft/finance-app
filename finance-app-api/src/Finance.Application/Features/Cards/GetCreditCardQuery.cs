using MediatR;

namespace Finance.Application.Features.Cards;

/// <summary>Gets the card data of an account, or <see langword="null"/> if it has not been stored.</summary>
public sealed record GetCreditCardQuery(Guid AccountId) : IRequest<CreditCardDto?>;
