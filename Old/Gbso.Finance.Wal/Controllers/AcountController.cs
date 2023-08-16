using AutoMapper;
using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Dtol;

using Gbso.Finance.Mol;
using Microsoft.AspNetCore.Mvc;

namespace Gbso.Finance.Wal.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class AcountController : BaseController
	{
		private IAcountService AcountService => nacountService.Value;
		private readonly Lazy<IAcountService> nacountService;

		public AcountController(IServiceProvider serviceProvider, Lazy<IAcountService> acountService) : base(serviceProvider)
		{
			this.nacountService = acountService;
		}

		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<AcountDto>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Get()
		{
			var acounts = AcountService.Get();
			var acounResults = Mapper.Map<IEnumerable<Acount>, IEnumerable<AcountDto>>(acounts);
			return new OkObjectResult(acounResults);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(AcountDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult GetById(int id)
		{
			var acount = AcountService.GetById(id);
			var acountResult = Mapper.Map<Acount, AcountDto>(acount);
			return new OkObjectResult(acountResult);
		}

		[HttpPost]
		[ProducesResponseType(typeof(AcountDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Post([FromBody] AcountDto entityDto)
		{
			var acount = Mapper.Map<AcountDto, Acount>(entityDto);
			var acountResult = AcountService.Set(acount);
			return new OkObjectResult(acountResult);
		}

		[HttpPut]
		[ProducesResponseType(typeof(AcountDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Put([FromBody] AcountDto personDto)
		{
			var acount = Mapper.Map<AcountDto, Acount>(personDto);
			var acountResult = AcountService.Update(acount);
			return new OkObjectResult(acountResult);
		}

		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Delete(int id)
		{
			AcountService.DeleteById(id);
			return new OkResult();
		}

		[HttpGet("{id}/note")]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult GetNotesByAcount(int id)
		{
			var note = AcountService.getNotes(id);
			var noteResult = Mapper.Map<List<Note>, List<NoteDto>>(note);
			return new OkObjectResult(noteResult);
		}
	}
}
