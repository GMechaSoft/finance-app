using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Tabla de personas. Las restricciones se configuran en la capa del proveedor con las constantes de
	/// <see cref="Domain.Models.Persona"/>.
	/// </summary>
	public sealed class PersonaEntity : IDomainEntity
	{
		/// <summary>Columna Id.</summary>
		public Guid Id { get; set; }
		/// <summary>Columna UsuarioId: dueño de la persona.</summary>
		public Guid UsuarioId { get; set; }
		/// <summary>Columna Nombre.</summary>
		public required string Nombre { get; set; }
		/// <summary>Columna SegundoNombre; NULL si no tiene.</summary>
		public string? SegundoNombre { get; set; }
		/// <summary>Columna PrimerApellido.</summary>
		public required string PrimerApellido { get; set; }
		/// <summary>Columna SegundoApellido; NULL si no tiene.</summary>
		public string? SegundoApellido { get; set; }
	}
}
