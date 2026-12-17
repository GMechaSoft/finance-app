using Finance.Application.Features.Concepts;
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
	public class ConceptController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public ConceptController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every concept, or only those of a category, active or not, ordered by name.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(ConceptDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ConceptDto[]>> List([FromQuery] Guid? categoryId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListConceptsQuery(categoryId), cancellationToken));

		/// <summary>Creates a concept.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(ConceptDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<ConceptDto>> Create([FromBody] CreateConceptCommand command, CancellationToken cancellationToken)
			=> CreatedAtAction(nameof(List), await _mediator.Send(command, cancellationToken));

		/// <summary>Renames a concept. The route id wins over the one in the body.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(ConceptDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<ConceptDto>> Update(Guid id, [FromBody] UpdateConceptCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Lets a concept be chosen again.</summary>
		[HttpPost("{id:guid}/activate")]
		[ProducesResponseType(typeof(ConceptDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ConceptDto>> Activate(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ChangeConceptStatusCommand(id, Activate: true), cancellationToken));

		/// <summary>Stops a concept from being chosen. The notes that already use it keep it.</summary>
		[HttpPost("{id:guid}/deactivate")]
		[ProducesResponseType(typeof(ConceptDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ConceptDto>> Deactivate(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ChangeConceptStatusCommand(id, Activate: false), cancellationToken));

		/// <summary>Deletes a concept without notes.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteConceptCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
