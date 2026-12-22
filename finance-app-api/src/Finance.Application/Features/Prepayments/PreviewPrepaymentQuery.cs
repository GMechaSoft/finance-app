using MediatR;

namespace Finance.Application.Features.Prepayments;

/// <summary>Shows what each way of applying an early payment leaves, without storing it.</summary>
public sealed record PreviewPrepaymentQuery : PrepaymentInput, IRequest<PrepaymentOptionsDto>;
