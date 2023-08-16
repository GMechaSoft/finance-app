using Gbso.Finance.Mol;

namespace Gbso.Finance.Dtol
{
	public class AutoMapperConfiguration : AutoMapper.Profile
	{
		public AutoMapperConfiguration()
		{
			#region Person
			CreateMap<Person, PersonDto>()
				.ForMember(x => x.Id, m => m.MapFrom(y => y.Id))
				.ForMember(x => x.Name, m => m.MapFrom(y => y.Name))
				.ForMember(x => x.SecondName, m => m.MapFrom(y => y.SecondName))
				.ForMember(x => x.SurName, m => m.MapFrom(y => y.SurName))
				.ForMember(x => x.SecondSurName, m => m.MapFrom(y => y.SecondSurName))
				.ReverseMap();
			#endregion
			#region Acount
			CreateMap<Acount, AcountDto>()
				.ForMember(x => x.Id, m => m.MapFrom(y => y.Id))
				.ForMember(x => x.Type, m => m.MapFrom(y => y.Type))
				.ForMember(x => x.StartingAmount, m => m.MapFrom(y => y.StartingAmount))
				.ForMember(x => x.PersonId, m => m.MapFrom(y => y.PersonId))
				.ReverseMap();
			#endregion
			#region Acount
			CreateMap<Note, NoteDto>()
				.ForMember(x => x.Id, m => m.MapFrom(y => y.Id))
				.ForMember(x => x.Value, m => m.MapFrom(y => y.Value))
				.ForMember(x => x.type, m => m.MapFrom(y => y.type))
				.ForMember(x => x.Comment, m => m.MapFrom(y => y.Comment))
				.ForMember(x => x.AcountId, m => m.MapFrom(y => y.AcountId))
				.ReverseMap();
			#endregion
		}
	}
}
