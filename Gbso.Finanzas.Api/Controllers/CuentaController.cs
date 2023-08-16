namespace Gbso.Finanzas.Api.Controllers
{
	//   [ApiController]
	//[Route("api/[Controller]")]
	//public class CuentaController : BaseController
	//{
	//	private RegistrarNotaService RegistrarCuentaService => _registrarCuentaService.Value;
	//	private readonly Lazy<RegistrarNotaService> _registrarCuentaService;

	//	public CuentaController(IServiceProvider serviceProvider, Lazy<RegistrarNotaService> registrarCuentaService) : base(serviceProvider)
	//	{
	//		this._registrarCuentaService = registrarCuentaService;
	//	}

	//	[HttpGet]
	//	[ProducesResponseType(typeof(IEnumerable<CuentaDto>), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	//	public async Task<IActionResult> Get()
	//	{
	//		var acounts = await RegistrarCuentaService.ListarAsync();
	//		var acounResults = Mapper.Map<IEnumerable<Cuenta>, IEnumerable<CuentaDto>>(acounts);
	//		return new OkObjectResult(acounResults);
	//	}

	//	[HttpGet("{id}")]
	//	[ProducesResponseType(typeof(CuentaDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	//	public async Task<IActionResult> GetById(int id)
	//	{
	//		var acount = await RegistrarCuentaService.ObtenerPorIdAsync(id);
	//		var acountResult = Mapper.Map<Cuenta, CuentaDto>(acount);
	//		return new OkObjectResult(acountResult);
	//	}

	//	[HttpPost]
	//	[ProducesResponseType(typeof(CuentaDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	//	public async Task<IActionResult> Post([FromBody] CuentaDto entityDto)
	//	{
	//		var acount = Mapper.Map<CuentaDto, Cuenta>(entityDto);
	//		var acountResult = await RegistrarCuentaService.CrearAsync(acount);
	//		return new OkObjectResult(acountResult);
	//	}

	//	[HttpPut]
	//	[ProducesResponseType(typeof(CuentaDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	//	public async Task<IActionResult> Put([FromBody] CuentaDto personDto)
	//	{
	//		var acount = Mapper.Map<CuentaDto, Cuenta>(personDto);
	//		var acountResult = await RegistrarCuentaService.ModificarAsync(acount);
	//		return new OkObjectResult(acountResult);
	//	}

	//	[HttpDelete("{id}")]
	//	[ProducesResponseType(StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	//	public async Task<IActionResult> Delete(int id)
	//	{
	//		await RegistrarCuentaService.EliminarPorIdAsync(id);
	//		return new OkResult();
	//	}

	//	[HttpGet("{id}/note")]
	//	[ProducesResponseType(typeof(NotaDto), StatusCodes.Status200OK)]
	//	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	//	public async Task<IActionResult> GetNotesByAcount(int id)
	//	{
	//		var note = await RegistrarCuentaService.ListarNotasAsync(id);
	//		var noteResult = Mapper.Map<List<Nota>, List<NotaDto>>(note);
	//		return new OkObjectResult(noteResult);
	//	}
	//}
}
