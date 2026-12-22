using Finance.Application.Features.Notes;
using Finance.Application.Features.Prepayments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Early payments of principal on card purchases and loans.</summary>
	[ApiController]
	[Route("api/Account/{accountId:guid}/prepayment")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public class PrepaymentController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller.</summary>
		public PrepaymentController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Shows what each way of applying the payment leaves, without storing it.</summary>
		[HttpGet("preview")]
		[ProducesResponseType(typeof(PrepaymentOptionsDto), StatusCodes.Status200OK)]
		public async Task<ActionResult<PrepaymentOptionsDto>> Preview(Guid accountId, [FromQuery] PreviewPrepaymentQuery query, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(query with { AccountId = accountId }, cancellationToken));

		/// <summary>Stores the payment.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status201Created)]
		public async Task<ActionResult<NoteDto>> Register(Guid accountId, [FromBody] RegisterPrepaymentCommand command, CancellationToken cancellationToken)
		{
			NoteDto note = await _mediator.Send(command with { AccountId = accountId }, cancellationToken);
			return Created($"/api/Note/{note.Id}", note);
		}
	}
}
