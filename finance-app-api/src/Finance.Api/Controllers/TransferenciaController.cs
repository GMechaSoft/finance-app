using Finance.Application.Features.Transferencias;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Transfers between accounts of the authenticated user, including payments of a card or a loan.</summary>
	/// <remarks>A transfer is its two notes: they are read, corrected and deleted in <see cref="NotaController"/>.</remarks>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class TransferenciaController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public TransferenciaController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Moves money between two accounts: a debit note in the origin and a credit note in the destination, linked.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(TransferenciaDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<TransferenciaDto>> Registrar([FromBody] TransferirCommand command, CancellationToken cancellationToken)
			=> StatusCode(StatusCodes.Status201Created, await _mediator.Send(command, cancellationToken));
	}
}
