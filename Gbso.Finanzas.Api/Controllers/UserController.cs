namespace Gbso.Finanzas.Api.Controllers
{
	//   [ApiController]
	//[Route("api/[Controller]")]
	//[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
	//[ProducesResponseType(typeof(BadRequestResponse), StatusCodes.Status400BadRequest)]
	//public class UserController : BaseController
	//{
	//	private IUsuarioService UsuarioService => _usuarioService.Value;
	//	private readonly Lazy<IUsuarioService> _usuarioService;

	//	public UserController(Lazy<IUsuarioService> usuarioService, IServiceProvider serviceProvider) : base(serviceProvider)
	//	{
	//		this._usuarioService = usuarioService;
	//	}

	//	[HttpGet]
	//	[ProducesResponseType(typeof(UsuarioDto[]), StatusCodes.Status200OK)]
	//	public async Task<IActionResult> Get()
	//	{
	//		var results = Mapper.Map<UsuarioDto[]>(await UsuarioService.ListarAsync());
	//		return new OkObjectResult(results);
	//	}

	//	[HttpGet("{id}")]
	//	[ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status404NotFound)]
	//	public async Task<IActionResult> Details(int id)
	//	{
	//		var result = Mapper.Map<UsuarioDto>(await UsuarioService.ObtenerPorIdAsync(id));
	//		return result != null ? new OkObjectResult(result) : new NotFoundResult();
	//	}

	//	[HttpPost]
	//	[ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
	//	public async Task<IActionResult> Post([FromBody] UsuarioDto entityDto)
	//	{
	//		var entity = Mapper.Map<Usuario>(entityDto);
	//		var result = Mapper.Map<UsuarioDto>(await UsuarioService.CrearAsync(entity));
	//		return result != null ? new OkObjectResult(result) : new BadRequestResult();
	//	}

	//	[HttpPut]
	//	[ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status404NotFound)]
	//	public async Task<IActionResult> Put([FromBody] UsuarioDto entityDto)
	//	{
	//		var entity = Mapper.Map<Usuario>(entityDto);
	//		var result = Mapper.Map<UsuarioDto>(await UsuarioService.ModificarAsync(entity));
	//		return new OkObjectResult(result);
	//	}

	//	[HttpDelete("{id}")]
	//	[ProducesResponseType(StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status404NotFound)]
	//	public async Task<IActionResult> Delete(int id)
	//	{
	//		await UsuarioService.DesactivarAsync(id);
	//		return new OkResult();
	//	}

	//	[HttpPost(nameof(ValidateUser))]
	//	[ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	//	public async Task<IActionResult> ValidateUser([FromBody] UsuarioDto entityDto)
	//	{
	//		var entity = Mapper.Map<Usuario>(entityDto);
	//		var result = await UsuarioService.ValidarAsync(entity);
	//		return result ? new OkResult() : new UnauthorizedResult();
	//	}
	//}
}
