using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Application.Handlers.Notas;
using Microsoft.AspNetCore.Mvc;

namespace Gbso.Finanzas.Api.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class NotaController : BaseController
	{
		private readonly Lazy<RegistrarNotaContableHandler> RegistrarNotaHandler;

		public NotaController(IServiceProvider serviceProvider, Lazy<RegistrarNotaContableHandler> registrarNotaHandler) : base(serviceProvider)
		{
			this.RegistrarNotaHandler = registrarNotaHandler;
		}

		//[HttpGet()]
		//[ProducesResponseType(typeof(IEnumerable<NotaDto>), StatusCodes.Status200OK)]
		//[ProducesResponseType(StatusCodes.Status400BadRequest)]
		//public async Task<IActionResult> ListarNotas()
		//{
		//	var notes = await RegistrarNotaHandler.ListarAsync();
		//	var noteResults = Mapper.Map<IEnumerable<Nota>, IEnumerable<NotaDto>>(notes);
		//	return new OkObjectResult(noteResults);
		//}

		//[HttpGet("{id}")]
		//[ProducesResponseType(typeof(NotaDto), StatusCodes.Status200OK)]
		//[ProducesResponseType(StatusCodes.Status400BadRequest)]
		//public async Task<IActionResult> GetById(int id)
		//{
		//	var note = await RegistrarNotaHandler.ObtenerPorIdAsync(id);
		//	var noteResult = Mapper.Map<Nota, NotaDto>(note!);
		//	return new OkObjectResult(noteResult);
		//}

		[HttpPost("note")]
		[ProducesResponseType(typeof(NotaDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<IActionResult> Post([FromBody] RegistrarNotaRequest registrarNotaRequest)
		{
			var noteResult = await RegistrarNotaHandler.Value.RegistrarNotaAsync(registrarNotaRequest);
			return new OkObjectResult(noteResult);
		}

		//[HttpPut()]
		//[ProducesResponseType(typeof(NotaDto), StatusCodes.Status200OK)]
		//[ProducesResponseType(StatusCodes.Status400BadRequest)]
		//public async Task<IActionResult> Put([FromBody] NotaDto personDto)
		//{
		//	var noteResult = await RegistrarNotaHandler.ModificarAsync(personDto);
		//	return new OkObjectResult(noteResult);
		//}

		//[HttpDelete("{id}")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[ProducesResponseType(StatusCodes.Status400BadRequest)]
		//public async Task<IActionResult> Delete(int id)
		//{
		//	await RegistrarNotaHandler.ObtenerPorIdAsync(id);
		//	return new OkResult();
		//}
	}
}
