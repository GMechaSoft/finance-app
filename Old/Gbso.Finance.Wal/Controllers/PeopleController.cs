using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Dtol;
using Gbso.Finance.Mol;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;

namespace Gbso.Finance.Wal.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PeopleController : BaseController
	{
		private IPeopleService PersonService => _personService.Value;
		private readonly Lazy<IPeopleService> _personService;

		public PeopleController(IServiceProvider serviceProvider, Lazy<IPeopleService> personService) : base(serviceProvider)
		{
			this._personService = personService;
		}

		[HttpPost]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Post([FromBody] PersonDto entityDto)
		{
			var entity = Mapper.Map<PersonDto, Person> (entityDto);
			var entityResult = PersonService.Set(entity);
			return new OkObjectResult(entityResult);
		}

		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<PersonDto>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Get()
		{
			var entity = PersonService.Get();
			var entityResult = Mapper.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(entity);
			return new OkObjectResult(entityResult);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult GetById(int id)
		{
			var entity = PersonService.GetById(id);
			var entityResult = Mapper.Map<Person, PersonDto>(entity);
			return new OkObjectResult(entityResult);
		}

		[HttpPut]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Put([FromBody] PersonDto personDto)
		{
			var entity = Mapper.Map<PersonDto, Person>(personDto);
			var entityResult = PersonService.Update(entity);
			return new OkObjectResult(entityResult);
		}

		[HttpDelete("{id}")]
		[ProducesResponseType(typeof(PersonDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Delete(int id)
		{
			PersonService.DeleteById(id);
			return new OkResult();
		}
	}
}
