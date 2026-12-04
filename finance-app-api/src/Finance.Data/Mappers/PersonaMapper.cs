using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Convierte entre <see cref="Persona"/> y <see cref="PersonaEntity"/>.
	/// Las cuentas de la persona no se mapean: se consultan por su propio repositorio.
	/// </summary>
	public sealed class PersonaMapper : IEntityMapper<Persona, PersonaEntity>
	{
		/// <summary>Instancia compartida: el mapper no tiene estado.</summary>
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
