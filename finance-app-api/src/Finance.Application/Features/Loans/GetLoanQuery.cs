using MediatR;

namespace Finance.Application.Features.Loans;

/// <summary>Gets the conditions of a loan, or <see langword="null"/> if they have not been stored.</summary>
public sealed record GetLoanQuery(Guid AccountId) : IRequest<LoanDto?>;
