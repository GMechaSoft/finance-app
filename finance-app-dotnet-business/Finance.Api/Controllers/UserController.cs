using Finance.Application.Dtos;
using Finance.Application.Handlers.Usuarios;
using Finance.Application.ValidationRules;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class UserController : BaseController
	{
		private readonly Lazy<RegistrarUsuarioRequestHandler> RegistrarUsuarioHandler;

		public UserController(IServiceProvider serviceProvider, Lazy<RegistrarUsuarioRequestHandler> registrarUsuarioHandler) : base(serviceProvider)
		{
			this.RegistrarUsuarioHandler = registrarUsuarioHandler;
		}

		[HttpPost]
		[ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		public async Task<IActionResult> Post([FromBody] RegistrarUsuarioRequest registrarUsuarioRequest)
		{
			try
			{
				var usuarioResult = await RegistrarUsuarioHandler.Value.RegistrarUsuarioAsync(registrarUsuarioRequest);
				return new OkObjectResult(usuarioResult);
			}
			catch (InvalidOperationException ex)
			{
				return Conflict(new { message = ex.Message });
			}
		}
	}
}
