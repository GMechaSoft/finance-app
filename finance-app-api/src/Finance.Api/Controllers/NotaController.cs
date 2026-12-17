using Finance.Application.Features.Notas;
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
	public class NotaController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public NotaController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every note, or only those of an account.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(NotaContableDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NotaContableDto[]>> Listar([FromQuery] Guid? cuentaId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarNotasContablesQuery(cuentaId), cancellationToken));

		/// <summary>Gets a note by id.</summary>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(NotaContableDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NotaContableDto>> Obtener(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ObtenerNotaContableQuery(id), cancellationToken));

		/// <summary>Registers a note: a credit adds to the account balance and a debit subtracts from it.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(NotaContableDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NotaContableDto>> Registrar([FromBody] RegistrarNotaContableCommand command, CancellationToken cancellationToken)
		{
			NotaContableDto nota = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Obtener), new { id = nota.Id }, nota);
		}

		/// <summary>Corrects a note and its effect on the balance. The account is ignored. In a transfer, the other note changes as well.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(NotaContableDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NotaContableDto>> Actualizar(Guid id, [FromBody] ActualizarNotaContableCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Deletes a note and removes its effect from the balance. In a transfer, the other note is deleted as well.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new EliminarNotaContableCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
