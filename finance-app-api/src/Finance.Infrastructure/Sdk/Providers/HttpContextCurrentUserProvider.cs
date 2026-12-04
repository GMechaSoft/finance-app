using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports.Providers;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Finance.Infrastructure.Sdk.Providers
{
	/// <summary>
	/// Reads the authenticated user from the <c>sub</c> claim of the request's access token.
	/// The JWT handler keeps the claim names as they are in the token (<c>MapInboundClaims = false</c>).
	/// </summary>
	internal sealed class HttpContextCurrentUserProvider : ICurrentUserProvider
	{
		private const string SessionRequiredMessage = "Se requiere iniciar sesión";

		private readonly IHttpContextAccessor _httpContextAccessor;

		public HttpContextCurrentUserProvider(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public Guid UserId
		{
			get
			{
				string? subject = _httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
				return Guid.TryParse(subject, out Guid userId) && userId != Guid.Empty
					? userId
					: throw new UnauthorizedException(SessionRequiredMessage);
			}
		}
	}
}
