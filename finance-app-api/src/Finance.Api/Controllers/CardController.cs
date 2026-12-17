using Finance.Application.Features.Cards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Data that only the credit card accounts have: days, credit limit and rates.</summary>
	[ApiController]
	[Route("api/Account/{accountId:guid}/card")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public class CardController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public CardController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Gets the card data of an account; 204 if it has not been stored yet.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(CreditCardDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<ActionResult<CreditCardDto>> Get(Guid accountId, CancellationToken cancellationToken)
			=> await _mediator.Send(new GetCreditCardQuery(accountId), cancellationToken) is { } card ? Ok(card) : NoContent();

		/// <summary>Stores the card data, or replaces it. Each rate is sent as annual or monthly and returned in both forms.</summary>
		[HttpPut]
		[ProducesResponseType(typeof(CreditCardDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<CreditCardDto>> Save(Guid accountId, [FromBody] SaveCreditCardCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { AccountId = accountId }, cancellationToken));

		/// <summary>Deletes the card data. The account and its notes stay.</summary>
		[HttpDelete]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<IActionResult> Delete(Guid accountId, CancellationToken cancellationToken)
		{
			await _mediator.Send(new DeleteCreditCardCommand(accountId), cancellationToken);
			return NoContent();
		}
	}
}
