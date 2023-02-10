using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Dtol;
using Gbso.Finance.Mol;
using Microsoft.AspNetCore.Mvc;

namespace Gbso.Finance.Wal.Controllers
{
	public class NoteController : BaseController
	{
		public INoteService NoteService { get => noteService.Value; }
		private readonly Lazy<INoteService> noteService;

		public NoteController(IServiceProvider serviceProvider, Lazy<INoteService> noteService) : base(serviceProvider)
		{
			this.noteService = noteService;
		}

		[HttpGet("note")]
		[ProducesResponseType(typeof(IEnumerable<NoteDto>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Get()
		{
			var notes = NoteService.Get();
			var noteResults = Mapper.Map<IEnumerable<Note>, IEnumerable<NoteDto>>(notes);
			return new OkObjectResult(noteResults);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult GetById(int id)
		{
			var note = NoteService.GetById(id);
			var noteResult = Mapper.Map<Note, NoteDto>(note);
			return new OkObjectResult(noteResult);
		}

		[HttpPost("note")]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Post([FromBody] NoteDto entityDto)
		{
			var note = Mapper.Map<NoteDto, Note>(entityDto);
			var noteResult = NoteService.Set(note);
			return new OkObjectResult(noteResult);
		}

		[HttpPut()]
		[ProducesResponseType(typeof(NoteDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Put([FromBody] NoteDto personDto)
		{
			var note = Mapper.Map<NoteDto, Note>(personDto);
			var noteResult = NoteService.Update(note);
			return new OkObjectResult(noteResult);
		}

		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult Delete(int id)
		{
			NoteService.DeleteById(id);
			return new OkResult();
		}
	}
}
