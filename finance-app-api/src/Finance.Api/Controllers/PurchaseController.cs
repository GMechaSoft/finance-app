using Finance.Application.Features.Purchases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>
	/// Purchases and cash advances of the credit cards, with their instalments. A purchase is a debit note: it is deleted
	/// with <c>DELETE api/Note/{id}</c>.
	/// </summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public class PurchaseController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public PurchaseController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists the purchases of a card, newest first. Every debit counts, also those without an instalment plan.</summary>
		[HttpGet("~/api/Account/{accountId:guid}/purchases")]
		[ProducesResponseType(typeof(PurchaseDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<PurchaseDto[]>> List(Guid accountId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListPurchasesQuery(accountId), cancellationToken));

		/// <summary>Registers a purchase. Without a rate, it takes the one of the card for purchases or for advances.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(PurchaseDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<PurchaseDto>> Create([FromBody] CreatePurchaseCommand command, CancellationToken cancellationToken)
		{
			PurchaseDto purchase = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(List), new { accountId = purchase.AccountId }, purchase);
		}

		/// <summary>Corrects a purchase, or defers to instalments a debit of the card that had none.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(PurchaseDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<PurchaseDto>> Update(Guid id, [FromBody] UpdatePurchaseCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
	}
}
