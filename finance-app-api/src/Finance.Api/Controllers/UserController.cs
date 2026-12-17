using Finance.Application.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>User registration and the authenticated user's profile.</summary>
	[ApiController]
	[Route("api/[Controller]")]
	[Produces("application/json")]
	public class UserController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public UserController(IMediator mediator)
		{
			this._mediator = mediator;
		}

		/// <summary>Registers a new user. It does not start a session: call POST api/Auth/login afterwards.</summary>
		[HttpPost]
		[AllowAnonymous]
		[ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<UserProfileDto>> Post([FromBody] RegisterUserCommand registerUserRequest, CancellationToken cancellationToken)
		{
			UserProfileDto user = await _mediator.Send(registerUserRequest, cancellationToken);
			return CreatedAtAction(nameof(Me), null, user);
		}

		/// <summary>Gets the profile of the authenticated user.</summary>
		[HttpGet("me")]
		[ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status401Unauthorized)]
		public async Task<ActionResult<UserProfileDto>> Me(CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetCurrentUserQuery(), cancellationToken));
	}
}
