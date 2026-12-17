using Finance.Application.Features.Notes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Notes of the authenticated user's accounts. Every change also moves the account balance.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class NoteController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public NoteController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every note, or only those of an account.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(NoteDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NoteDto[]>> List([FromQuery] Guid? accountId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListNotesQuery(accountId), cancellationToken));

		/// <summary>Gets a note by id.</summary>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NoteDto>> Get(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetNoteQuery(id), cancellationToken));

		/// <summary>Registers a note: a credit adds to the account balance and a debit subtracts from it.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NoteDto>> Create([FromBody] CreateNoteCommand command, CancellationToken cancellationToken)
		{
			NoteDto note = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Get), new { id = note.Id }, note);
		}

		/// <summary>Corrects a note and its effect on the balance. The account is ignored. In a transfer, the other note changes as well.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NoteDto>> Update(Guid id, [FromBody] UpdateNoteCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Deletes a note and removes its effect from the balance. In a transfer, the other note is deleted as well.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteNoteCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
