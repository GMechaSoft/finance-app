using MediatR;

namespace Finance.Application.Features.Users;

/// <summary>Ends the kept session of a token, if there is one.</summary>
public sealed record EndSessionCommand(string? Token) : IRequest;
