using Finance.Application.Features.Extractos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>
	/// Statements of the credit cards. They are computed, not stored. A statement is paid with <c>POST api/Transferencia</c>
	/// to the account of the card.
	/// </summary>
	[ApiController]
	[Route("api/Cuenta/{cuentaId:guid}/extracto")]
	[Produces("application/json")]
	[ProducesResponseType(typeof(ExtractoDto), StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status409Conflict)]
	public class ExtractoController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public ExtractoController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Gets the statement that bills a date; without <paramref name="fecha"/>, the last one closed.</summary>
		[HttpGet]
		public async Task<ActionResult<ExtractoDto>> Obtener(Guid cuentaId, [FromQuery] DateOnly? fecha, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ObtenerExtractoQuery(cuentaId, fecha), cancellationToken));

		/// <summary>
		/// Charges the interest of a closed statement to the balance of the card, with one debit note. If it is repeated, the
		/// note takes the current interest.
		/// </summary>
		[HttpPost("intereses")]
		public async Task<ActionResult<ExtractoDto>> RegistrarIntereses(Guid cuentaId, [FromQuery] DateOnly? fecha, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new RegistrarInteresesCommand(cuentaId, fecha), cancellationToken));
	}
}
