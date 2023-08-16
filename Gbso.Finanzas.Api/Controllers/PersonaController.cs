//using Gbso.Finanzas.Domain.Dto;
//using Gbso.Finanzas.Domain.Entity;
//using Gbso.Finanzas.Domain.Port.Service;
//using Microsoft.AspNetCore.Mvc;

//namespace Gbso.Finanzas.Api.Controllers
//{
//	[ApiController]
//	[Route("api/[controller]")]
//	public class PersonaController : BaseController
//	{
//		private PersonaService<PersonaDto> PersonaService => _personaService.Value;
//		private readonly Lazy<PersonaService<PersonaDto>> _personaService;

//		public PersonaController(IServiceProvider serviceProvider, Lazy<PersonaService<PersonaDto>> personaService) : base(serviceProvider)
//		{
//			this._personaService = personaService;
//		}

//		[HttpPost]
//		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status400BadRequest)]
//		public async Task<IActionResult> Post([FromBody] PersonaDto entityDto)
//		{
//			var entity = Mapper.Map<PersonaDto, Persona>(entityDto);
//			var entityResult = PersonaService.CrearAsync(entity);
//			return new OkObjectResult(entityResult);
//		}

//		[HttpGet]
//		[ProducesResponseType(typeof(IEnumerable<PersonaDto>), StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status400BadRequest)]
//		public async Task<IActionResult> Get()
//		{
//			var entity = await PersonaService.ListarAsync();
//			var entityResult = Mapper.Map<IEnumerable<Persona>, IEnumerable<PersonaDto>>(entity);
//			return new OkObjectResult(entityResult);
//		}

//		[HttpGet("{id}")]
//		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status400BadRequest)]
//		public async Task<IActionResult> GetById(int id)
//		{
//			var entity = await PersonaService.ObtenerPorIdAsync(id);
//			var entityResult = Mapper.Map<Persona, PersonaDto>(entity);
//			return new OkObjectResult(entityResult);
//		}

//		[HttpPut]
//		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status400BadRequest)]
//		public async Task<IActionResult> Put([FromBody] PersonaDto personDto)
//		{
//			var entity = Mapper.Map<PersonaDto, Persona>(personDto);
//			var entityResult = PersonaService.ModificarAsync(entity);
//			return new OkObjectResult(entityResult);
//		}

//		[HttpDelete("{id}")]
//		[ProducesResponseType(typeof(PersonaDto), StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status400BadRequest)]
//		public async Task<IActionResult> Delete(int id)
//		{
//			await PersonaService.EliminarPorIdAsync(id);
//			return new OkResult();
//		}
//	}
//}
