using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Converts between <see cref="Person"/> and <see cref="PersonEntity"/>.
	/// The accounts of the person are not mapped: they are read through their own repository.
	/// </summary>
	public sealed class PersonMapper : IEntityMapper<Person, PersonEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly PersonMapper Instance = new();

		private PersonMapper()
		{
		}

		/// <inheritdoc />
		public PersonEntity ToEntity(Person model) => new()
		{
			Id = model.Id,
			UserId = model.UserId,
			Name = model.Name,
			MiddleName = model.MiddleName,
			FirstSurname = model.FirstSurname,
			SecondSurname = model.SecondSurname
		};

		/// <inheritdoc />
		public Person ToModel(PersonEntity entity)
			=> new(entity.Id, entity.UserId, entity.Name, entity.MiddleName, entity.FirstSurname, entity.SecondSurname);
	}
}
