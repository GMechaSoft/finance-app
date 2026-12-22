using Finance.Application.Features.ScheduledMovements;
using Finance.Application.Features.Statements;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>
	/// Statements of the credit cards. They are computed, not stored. A statement is paid with <c>POST api/Transfer</c>
	/// to the account of the card, or scheduled with <c>POST payment</c> and done later.
	/// </summary>
	[ApiController]
	[Route("api/Account/{accountId:guid}/statement")]
	[Produces("application/json")]
	[ProducesResponseType(typeof(StatementDto), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public class StatementController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public StatementController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Gets the statement that bills a date; without <paramref name="date"/>, the last one closed.</summary>
		[HttpGet]
		public async Task<ActionResult<StatementDto>> Get(Guid accountId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetStatementQuery(accountId, date), cancellationToken));

		/// <summary>
		/// Charges the interest of a closed statement to the balance of the card, with one debit note. If it is repeated, the
		/// note takes the current interest.
		/// </summary>
		[HttpPost("interest")]
		public async Task<ActionResult<StatementDto>> RegisterInterest(Guid accountId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new RegisterInterestCommand(accountId, date), cancellationToken));

		/// <summary>
		/// Schedules the payment of a statement: a pending transfer to the card for what is left to pay, dated on its payment
		/// due date. Its origin is chosen when it is done.
		/// </summary>
		[HttpPost("payment")]
		[ProducesResponseType(typeof(ScheduledMovementDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<ScheduledMovementDto>> SchedulePayment(Guid accountId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
		{
			ScheduledMovementDto payment = await _mediator.Send(new SchedulePaymentCommand(accountId, date), cancellationToken);
			return CreatedAtAction(nameof(ScheduledMovementController.Get), "ScheduledMovement", new { id = payment.Id }, payment);
		}
	}
}
