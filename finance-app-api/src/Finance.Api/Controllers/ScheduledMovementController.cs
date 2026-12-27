using Finance.Application.Features.ScheduledMovements;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>
	/// Scheduled movements of the authenticated user (ADR-0022): income, expenses and transfers expected in a month. They
	/// move no balance until they are marked done, which stores their note or transfer.
	/// </summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class ScheduledMovementController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public ScheduledMovementController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists the plans, oldest first: those of a month (<c>yyyy-MM</c>), of an account, and only done or only pending ones.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(ScheduledMovementDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ScheduledMovementDto[]>> List([FromQuery] string? month, [FromQuery] Guid? accountId, [FromQuery] bool? done, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListScheduledMovementsQuery(month, accountId, done), cancellationToken));

		/// <summary>Gets a plan by id.</summary>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(ScheduledMovementDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ScheduledMovementDto>> Get(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetScheduledMovementQuery(id), cancellationToken));

		/// <summary>Stores a pending plan. Its accounts are optional until it is done.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(ScheduledMovementDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ScheduledMovementDto>> Create([FromBody] CreateScheduledMovementCommand command, CancellationToken cancellationToken)
		{
			ScheduledMovementDto plan = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Get), new { id = plan.Id }, plan);
		}

		/// <summary>Changes a pending plan. A done one is corrected through its note (409).</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(ScheduledMovementDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<ScheduledMovementDto>> Update(Guid id, [FromBody] UpdateScheduledMovementCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Marks a pending plan done: stores its note or transfer with the real amount, date and accounts.</summary>
		[HttpPost("{id:guid}/done")]
		[ProducesResponseType(typeof(ScheduledMovementDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<ScheduledMovementDto>> MarkDone(Guid id, [FromBody] MarkScheduledMovementDoneCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Deletes a plan. The note of a done plan stays.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteScheduledMovementCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
