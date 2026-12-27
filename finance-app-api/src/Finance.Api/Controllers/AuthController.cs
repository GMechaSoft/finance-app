using Finance.Application.Features.Users;
using Finance.Infrastructure.Sdk.Web;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Session endpoints: exchanges credentials for an access token.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	public class AuthController : ControllerBase
	{
		private readonly IMediator _mediator;
		private readonly SessionCookie _cookie;

		/// <summary>Creates the controller.</summary>
		public AuthController(IMediator mediator, SessionCookie cookie)
		{
			_mediator = mediator;
			_cookie = cookie;
		}

		/// <summary>
		/// Signs in with a user name or email. With <c>rememberMe</c>, the browser also gets a cookie that keeps the
		/// session after it is closed; without it, any earlier one ends.
		/// </summary>
		[HttpPost("login")]
		[AllowAnonymous]
		[ProducesResponseType(typeof(SessionDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<ActionResult<SessionDto>> Login([FromBody] SignInCommand command, CancellationToken cancellationToken)
		{
			SessionDto session = await _mediator.Send(command, cancellationToken);

			string? previous = _cookie.Read(Request);
			if (previous is not null) await _mediator.Send(new EndSessionCommand(previous), cancellationToken);
			if (session.Remembered is { } remembered) _cookie.Write(Response, remembered.Token, remembered.ExpiresAt);
			else if (previous is not null) _cookie.Delete(Response);

			Response.Headers.CacheControl = "no-store";
			return Ok(session);
		}

		/// <summary>New access token for the browser that holds the session cookie.</summary>
		[HttpPost("refresh")]
		[AllowAnonymous]
		[ProducesResponseType(typeof(SessionDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<ActionResult<SessionDto>> Refresh(
			[FromHeader(Name = SessionCookie.RequiredHeader)] string? requestMark, CancellationToken cancellationToken)
		{
			if (string.IsNullOrEmpty(requestMark)) return BadRequest();

			SessionDto session = await _mediator.Send(new RenewSessionCommand(_cookie.Read(Request)), cancellationToken);
			if (session.Remembered is { } remembered) _cookie.Write(Response, remembered.Token, remembered.ExpiresAt);

			Response.Headers.CacheControl = "no-store";
			return Ok(session);
		}

		/// <summary>Ends the session of the cookie, here and on the server.</summary>
		[HttpPost("logout")]
		[AllowAnonymous]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> Logout(
			[FromHeader(Name = SessionCookie.RequiredHeader)] string? requestMark, CancellationToken cancellationToken)
		{
			if (string.IsNullOrEmpty(requestMark)) return BadRequest();

			await _mediator.Send(new EndSessionCommand(_cookie.Read(Request)), cancellationToken);
			_cookie.Delete(Response);
			return NoContent();
		}
	}
}
