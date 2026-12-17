using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Converts between <see cref="Persona"/> and <see cref="PersonaEntity"/>.
	/// The accounts of the person are not mapped: they are read through their own repository.
	/// </summary>
	public sealed class PersonaMapper : IEntityMapper<Persona, PersonaEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly PersonaMapper Instance = new();

		private PersonaMapper()
		{
		}

		/// <inheritdoc />
		public PersonaEntity ToEntity(Persona model) => new()
		{
			Id = model.Id,
			UsuarioId = model.UsuarioId,
			Nombre = model.Nombre,
			SegundoNombre = model.SegundoNombre,
			PrimerApellido = model.PrimerApellido,
			SegundoApellido = model.SegundoApellido
		};

		/// <inheritdoc />
		public Persona ToModel(PersonaEntity entity)
			=> new(entity.Id, entity.UsuarioId, entity.Nombre, entity.SegundoNombre, entity.PrimerApellido, entity.SegundoApellido);
	}
}
