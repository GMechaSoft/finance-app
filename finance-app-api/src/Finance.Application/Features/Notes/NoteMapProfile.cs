using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Notes
{
	/// <summary>AutoMapper maps from <see cref="Note"/> to <see cref="NoteDto"/> and from <see cref="NoteInput"/> to a new <see cref="Note"/>.</summary>
	public class NoteMapProfile : Profile
	{
		/// <summary>Registers the note maps.</summary>
		public NoteMapProfile()
		{
			CreateMap<Note, NoteDto>()
				.ForMember(dto => dto.InstalmentCount, opt => opt.MapFrom(note => note.InstalmentPlan == null ? null : (int?)note.InstalmentPlan.InstalmentCount));

			// Only to create: updating loads the model and calls Note.Update.
			// The model normalizes and validates; ForAllMembers keeps AutoMapper from writing to it afterwards.
			CreateMap<NoteInput, Note>()
				.ConstructUsing(dto => new Note(dto.Amount, dto.Type, dto.Date, dto.Comment, dto.AccountId, dto.CategoryId, dto.ConceptId, null))
				.ForAllMembers(opt => opt.Ignore());
		}
	}
}
