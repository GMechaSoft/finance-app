using MediatR;

namespace Finance.Application.Features.Loans;

/// <summary>Gets the expected instalments of a loan; its conditions must be stored.</summary>
public sealed record GetLoanScheduleQuery(Guid AccountId) : IRequest<LoanScheduleDto>;
