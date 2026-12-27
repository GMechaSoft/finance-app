using MediatR;

namespace Finance.Application.Features.Loans;

/// <summary>Shows what each way of applying an extra payment leaves, without storing it.</summary>
public sealed record PreviewPrepaymentQuery : PrepaymentInput, IRequest<PrepaymentOptionsDto>;
