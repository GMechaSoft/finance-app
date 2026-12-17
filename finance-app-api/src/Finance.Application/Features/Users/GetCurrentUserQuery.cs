using MediatR;

namespace Finance.Application.Features.Users;

/// <summary>Gets the profile of the authenticated user.</summary>
public sealed record GetCurrentUserQuery : IRequest<UserProfileDto>;
