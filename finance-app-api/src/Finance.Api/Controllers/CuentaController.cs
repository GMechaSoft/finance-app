using Finance.Application.Features.CuentasContables;
using Finance.Application.Features.Notas;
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
	public class CuentaController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public CuentaController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every account, or only those of a person.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(CuentaContableDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CuentaContableDto[]>> Listar([FromQuery] Guid? personaId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarCuentasContablesQuery(personaId), cancellationToken));

		/// <summary>Gets an account by id.</summary>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(CuentaContableDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CuentaContableDto>> Obtener(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ObtenerCuentaContableQuery(id), cancellationToken));

		/// <summary>Lists the notes of an account, newest first.</summary>
		[HttpGet("{id:guid}/notas")]
		[ProducesResponseType(typeof(NotaContableDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<NotaContableDto[]>> ListarNotas(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarNotasContablesQuery(id), cancellationToken));

		/// <summary>Creates an account for an existing person, with its opening balance.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(CuentaContableDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CuentaContableDto>> Registrar([FromBody] RegistrarCuentaContableCommand command, CancellationToken cancellationToken)
		{
			CuentaContableDto cuenta = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Obtener), new { id = cuenta.Id }, cuenta);
		}

		/// <summary>Updates the editable data. The owner and the balance are ignored: the balance only moves through notes.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(CuentaContableDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CuentaContableDto>> Actualizar(Guid id, [FromBody] ActualizarCuentaContableCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>
		/// Recomputes the balance from the opening balance and the stored notes, and returns the account.
		/// Repairs a balance that drifted (e.g. two movements stored at the same time); it can be repeated safely.
		/// </summary>
		[HttpPost("{id:guid}/recalcular-saldo")]
		[ProducesResponseType(typeof(CuentaContableDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CuentaContableDto>> RecalcularSaldo(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new RecalcularSaldoCuentaContableCommand(id), cancellationToken));

		/// <summary>Deletes an account without notes.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new EliminarCuentaContableCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
