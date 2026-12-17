using MediatR;

namespace Finance.Application.Features.Accounts;

/// <summary>Deletes an account that has no notes.</summary>
public sealed record DeleteAccountCommand(Guid Id) : IRequest;
