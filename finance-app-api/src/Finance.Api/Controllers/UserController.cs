using Finance.Application.Dtos;
using Finance.Application.Handlers.Usuarios;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class UserController : ControllerBase
	{
		private readonly IMediator _mediator;

		public UserController(IMediator mediator)
		{
			this._mediator = mediator;
		}

		[HttpPost]
		[ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Post([FromBody] RegistrarUsuarioRequest registrarUsuarioRequest)
		{
			var usuarioResult = await _mediator.Send(registrarUsuarioRequest);
			return new OkObjectResult(usuarioResult);
		}
	}
}
