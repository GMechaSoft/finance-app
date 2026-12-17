using Finance.Application.Features.Categorias;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Categories of the authenticated user, to classify notes.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class CategoriaController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public CategoriaController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every category, active or not, ordered by name.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(CategoriaDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<CategoriaDto[]>> Listar(CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarCategoriasQuery(), cancellationToken));

		/// <summary>Creates a category.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<CategoriaDto>> Registrar([FromBody] RegistrarCategoriaCommand command, CancellationToken cancellationToken)
			=> CreatedAtAction(nameof(Listar), await _mediator.Send(command, cancellationToken));

		/// <summary>Renames a category. The route id wins over the one in the body.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<CategoriaDto>> Actualizar(Guid id, [FromBody] ActualizarCategoriaCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Lets a category be chosen again.</summary>
		[HttpPost("{id:guid}/activar")]
		[ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CategoriaDto>> Activar(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new CambiarEstadoCategoriaCommand(id, Activar: true), cancellationToken));

		/// <summary>Stops a category from being chosen. The notes that already use it keep it.</summary>
		[HttpPost("{id:guid}/desactivar")]
		[ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CategoriaDto>> Desactivar(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new CambiarEstadoCategoriaCommand(id, Activar: false), cancellationToken));

		/// <summary>Deletes a category without notes, together with its concepts.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new EliminarCategoriaCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
