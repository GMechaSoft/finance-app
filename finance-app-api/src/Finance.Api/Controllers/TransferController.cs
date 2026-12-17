using Finance.Application.Features.Transfers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Transfers between accounts of the authenticated user, including payments of a card or a loan.</summary>
	/// <remarks>A transfer is its two notes: they are read, corrected and deleted in <see cref="NoteController"/>.</remarks>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class TransferController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public TransferController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Moves money between two accounts: a debit note in the origin and a credit note in the destination, linked.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(TransferDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<TransferDto>> Create([FromBody] TransferCommand command, CancellationToken cancellationToken)
			=> StatusCode(StatusCodes.Status201Created, await _mediator.Send(command, cancellationToken));
	}
}
