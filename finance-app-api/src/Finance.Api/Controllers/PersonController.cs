using Finance.Application.Features.Accounts;
using Finance.Application.Features.Persons;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Persons owned by the authenticated user.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class PersonController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public PersonController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists the persons of the authenticated user.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(PersonDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<PersonDto[]>> List(CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListPersonsQuery(), cancellationToken));

		/// <summary>Gets a person by id.</summary>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<PersonDto>> Get(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new GetPersonQuery(id), cancellationToken));

		/// <summary>Lists the accounts of a person.</summary>
		[HttpGet("{id:guid}/accounts")]
		[ProducesResponseType(typeof(AccountDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<AccountDto[]>> ListAccounts(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListAccountsQuery(id), cancellationToken));

		/// <summary>Creates a person owned by the authenticated user.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<PersonDto>> Create([FromBody] CreatePersonCommand command, CancellationToken cancellationToken)
		{
			PersonDto person = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Get), new { id = person.Id }, person);
		}

		/// <summary>Updates the names of a person. The route id wins over the one in the body.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<PersonDto>> Update(Guid id, [FromBody] UpdatePersonCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		/// <summary>Deletes a person without accounts.</summary>
		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeletePersonCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
