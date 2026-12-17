using Finance.Application.Features.Compras;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>
	/// Purchases and cash advances of the credit cards, with their instalments. A purchase is a debit note: it is deleted
	/// with <c>DELETE api/Nota/{id}</c>.
	/// </summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public class CompraController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public CompraController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists the purchases of a card, newest first. Every debit counts, also those without an instalment plan.</summary>
		[HttpGet("~/api/Cuenta/{cuentaId:guid}/compras")]
		[ProducesResponseType(typeof(CompraDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<CompraDto[]>> Listar(Guid cuentaId, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarComprasQuery(cuentaId), cancellationToken));

		/// <summary>Registers a purchase. Without a rate, it takes the one of the card for purchases or for advances.</summary>
		[HttpPost]
		[ProducesResponseType(typeof(CompraDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<CompraDto>> Registrar([FromBody] RegistrarCompraCommand command, CancellationToken cancellationToken)
		{
			CompraDto compra = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Listar), new { cuentaId = compra.CuentaId }, compra);
		}

		/// <summary>Corrects a purchase, or defers to instalments a debit of the card that had none.</summary>
		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(CompraDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<CompraDto>> Actualizar(Guid id, [FromBody] ActualizarCompraCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));
	}
}
