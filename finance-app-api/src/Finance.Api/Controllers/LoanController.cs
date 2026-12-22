using Finance.Application.Features.Loans;
using Finance.Application.Features.Notes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Conditions of the loan accounts and their expected instalments.</summary>
	[ApiController]
	[Route("api/Account/{accountId:guid}/loan")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public class LoanController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public LoanController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Gets the conditions of a loan; 204 if they have not been stored yet.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<ActionResult<LoanDto>> Get(Guid accountId, CancellationToken cancellationToken)
			=> await _mediator.Send(new GetLoanQuery(accountId), cancellationToken) is { } loan ? Ok(loan) : NoContent();

		/// <summary>Stores the conditions of a loan, or replaces them. The rate is sent as EA, MV or NMV and returned in the three forms.</summary>
		[HttpPut]
		[ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<LoanDto>> Save(Guid accountId, [FromBody] SaveLoanCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { AccountId = accountId }, cancellationToken));

		/// <summary>Deletes the conditions of a loan. The account and its notes stay.</summary>
		[HttpDelete]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<IActionResult> Delete(Guid accountId, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteLoanCommand(accountId), cancellationToken);
			return NoContent();
		}

		/// <summary>Gets the expected instalments of a loan, computed from its conditions; 409 without them.</summary>
		[HttpGet("schedule")]
		[ProducesResponseType(typeof(LoanScheduleDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<LoanScheduleDto>> GetSchedule(Guid accountId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetLoanScheduleQuery(accountId), cancellationToken));

		/// <summary>Shows what each way of applying an extra payment to principal leaves, without storing it.</summary>
		[HttpGet("prepayment/preview")]
		[ProducesResponseType(typeof(PrepaymentOptionsDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<PrepaymentOptionsDto>> PreviewPrepayment(Guid accountId, [FromQuery] PreviewPrepaymentQuery query, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(query with { AccountId = accountId }, cancellationToken));

		/// <summary>Stores an extra payment to principal.</summary>
		[HttpPost("prepayment")]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<NoteDto>> Prepay(Guid accountId, [FromBody] RegisterPrepaymentCommand command, CancellationToken cancellationToken)
		{
			NoteDto note = await _mediator.Send(command with { AccountId = accountId }, cancellationToken);
			return Created($"/api/Note/{note.Id}", note);
		}
	}
}
