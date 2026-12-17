using Finance.Application.Features.Categories;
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
	public class CategoryController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public CategoryController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists every category, active or not, ordered by name.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(CategoryDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<CategoryDto[]>> List(CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListCategoriesQuery(), cancellationToken));

		/// <summary>Creates a category.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
			=> CreatedAtAction(nameof(List), await _mediator.Send(command, cancellationToken));

		/// <summary>Renames a category. The route id wins over the one in the body.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<CategoryDto>> Update(Guid id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Lets a category be chosen again.</summary>
		[HttpPost("{id:guid}/activate")]
		[ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CategoryDto>> Activate(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ChangeCategoryStatusCommand(id, Activate: true), cancellationToken));

		/// <summary>Stops a category from being chosen. The notes that already use it keep it.</summary>
		[HttpPost("{id:guid}/deactivate")]
		[ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CategoryDto>> Deactivate(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ChangeCategoryStatusCommand(id, Activate: false), cancellationToken));

		/// <summary>Deletes a category without notes, together with its concepts.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteCategoryCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
