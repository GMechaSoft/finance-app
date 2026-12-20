using MediatR;

namespace Finance.Application.Features.Loans;

/// <summary>Deletes the conditions of a loan; the account stays.</summary>
public sealed record DeleteLoanCommand(Guid AccountId) : IRequest;
