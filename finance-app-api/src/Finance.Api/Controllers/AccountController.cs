using Finance.Application.Features.Accounts;
using Finance.Application.Features.Notes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Accounts of the authenticated user's persons, and their notes.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class AccountController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public AccountController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every account, or only those of a person.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(AccountDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<AccountDto[]>> List([FromQuery] Guid? personId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListAccountsQuery(personId), cancellationToken));

		/// <summary>Gets an account by id.</summary>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<AccountDto>> Get(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetAccountQuery(id), cancellationToken));

		/// <summary>Lists the notes of an account, newest first.</summary>
		[HttpGet("{id:guid}/notes")]
		[ProducesResponseType(typeof(NoteDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NoteDto[]>> ListNotes(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListNotesQuery(id), cancellationToken));

		/// <summary>Creates an account for an existing person, with its opening balance.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<AccountDto>> Create([FromBody] CreateAccountCommand command, CancellationToken cancellationToken)
		{
			AccountDto account = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Get), new { id = account.Id }, account);
		}

		/// <summary>Updates the editable data. The owner and the balance are ignored: the balance only moves through notes.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<AccountDto>> Update(Guid id, [FromBody] UpdateAccountCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>
		/// Recomputes the balance from the opening balance and the stored notes, and returns the account.
		/// Repairs a balance that drifted (e.g. two movements stored at the same time); it can be repeated safely.
		/// </summary>
		[HttpPost("{id:guid}/recalculate-balance")]
		[ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<AccountDto>> RecalculateBalance(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new RecalculateAccountBalanceCommand(id), cancellationToken));

		/// <summary>Deletes an account without notes.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteAccountCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
