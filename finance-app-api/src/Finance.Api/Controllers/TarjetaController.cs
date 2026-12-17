using Finance.Application.Features.Tarjetas;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Data that only the credit card accounts have: days, credit limit and rates.</summary>
	[ApiController]
	[Route("api/Cuenta/{cuentaId:guid}/tarjeta")]
	[Produces("application/json")]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public class TarjetaController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public TarjetaController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Gets the card data of an account; 204 if it has not been stored yet.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(TarjetaCreditoDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<ActionResult<TarjetaCreditoDto>> Obtener(Guid cuentaId, CancellationToken cancellationToken)
			=> await _mediator.Send(new ObtenerTarjetaCreditoQuery(cuentaId), cancellationToken) is { } tarjeta ? Ok(tarjeta) : NoContent();

		/// <summary>Stores the card data, or replaces it. Each rate is sent as annual or monthly and returned in both forms.</summary>
		[HttpPut]
		[ProducesResponseType(typeof(TarjetaCreditoDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<ActionResult<TarjetaCreditoDto>> Guardar(Guid cuentaId, [FromBody] GuardarTarjetaCreditoCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { CuentaId = cuentaId }, cancellationToken));

		/// <summary>Deletes the card data. The account and its notes stay.</summary>
		[HttpDelete]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<IActionResult> Eliminar(Guid cuentaId, CancellationToken cancellationToken)
		{
			await _mediator.Send(new EliminarTarjetaCreditoCommand(cuentaId), cancellationToken);
			return NoContent();
		}
	}
}
