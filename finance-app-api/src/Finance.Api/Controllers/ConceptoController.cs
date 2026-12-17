using Finance.Application.Features.Conceptos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Concepts: the detail inside each of the authenticated user's categories.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class ConceptoController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public ConceptoController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every concept, or only those of a category, active or not, ordered by name.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(ConceptoDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ConceptoDto[]>> Listar([FromQuery] Guid? categoriaId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarConceptosQuery(categoriaId), cancellationToken));

		/// <summary>Creates a concept.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(ConceptoDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<ConceptoDto>> Registrar([FromBody] RegistrarConceptoCommand command, CancellationToken cancellationToken)
			=> CreatedAtAction(nameof(Listar), await _mediator.Send(command, cancellationToken));

		/// <summary>Renames a concept. The route id wins over the one in the body.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(ConceptoDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<ConceptoDto>> Actualizar(Guid id, [FromBody] ActualizarConceptoCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Lets a concept be chosen again.</summary>
		[HttpPost("{id:guid}/activar")]
		[ProducesResponseType(typeof(ConceptoDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ConceptoDto>> Activar(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new CambiarEstadoConceptoCommand(id, Activar: true), cancellationToken));

		/// <summary>Stops a concept from being chosen. The notes that already use it keep it.</summary>
		[HttpPost("{id:guid}/desactivar")]
		[ProducesResponseType(typeof(ConceptoDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ConceptoDto>> Desactivar(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new CambiarEstadoConceptoCommand(id, Activar: false), cancellationToken));

		/// <summary>Deletes a concept without notes.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new EliminarConceptoCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
