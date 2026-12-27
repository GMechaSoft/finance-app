using MediatR;

namespace Finance.Application.Features.Users;

/// <summary>Gets a new access token from a kept session.</summary>
public sealed record RenewSessionCommand(string? Token) : IRequest<SessionDto>;
