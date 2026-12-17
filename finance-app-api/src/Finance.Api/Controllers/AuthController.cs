using Finance.Application.Features.Users;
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

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public AuthController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Checks the user name (or email) and password, and returns an access token.</summary>
		[HttpPost("login")]
		[AllowAnonymous]
		[ProducesResponseType(typeof(SessionDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<ActionResult<SessionDto>> Login([FromBody] SignInCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command, cancellationToken));
	}
}
