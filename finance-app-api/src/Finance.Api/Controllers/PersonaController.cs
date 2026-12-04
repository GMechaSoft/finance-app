using Finance.Application.Features.CuentasContables;
using Finance.Application.Features.Personas;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Every action requires a session (fallback policy); only the owner's data is visible, anything else is 404.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class PersonaController : ControllerBase
	{
		private readonly IMediator _mediator;

		public PersonaController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(typeof(PersonaDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<PersonaDto[]>> Listar(CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarPersonasQuery(), cancellationToken));

		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<PersonaDto>> Obtener(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ObtenerPersonaQuery(id), cancellationToken));

		[HttpGet("{id:guid}/cuentas")]
		[ProducesResponseType(typeof(CuentaContableDto[]), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CuentaContableDto[]>> ListarCuentas(Guid id, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListarCuentasContablesQuery(id), cancellationToken));

		[HttpPost]
		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<PersonaDto>> Registrar([FromBody] RegistrarPersonaCommand command, CancellationToken cancellationToken)
		{
			PersonaDto persona = await _mediator.Send(command, cancellationToken);
			return CreatedAtAction(nameof(Obtener), new { id = persona.Id }, persona);
		}

		[HttpPut("{id:guid}")]
		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<PersonaDto>> Actualizar(Guid id, [FromBody] ActualizarPersonaCommand command, CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(command with { Id = id }, cancellationToken));

		[HttpDelete("{id:guid}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
		{
			await _mediator.Send(new EliminarPersonaCommand(id), cancellationToken);
			return NoContent();
		}
	}
}
