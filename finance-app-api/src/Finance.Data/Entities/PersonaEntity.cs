using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of persons. The provider layer configures its constraints with the constants of
	/// <see cref="Domain.Models.Persona"/>.
	/// </summary>
	public sealed class PersonaEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>UsuarioId column: owner of the person.</summary>
		public Guid UsuarioId { get; set; }
		/// <summary>Nombre column.</summary>
		public required string Nombre { get; set; }
		/// <summary>SegundoNombre column; NULL if there is none.</summary>
		public string? SegundoNombre { get; set; }
		/// <summary>PrimerApellido column.</summary>
		public required string PrimerApellido { get; set; }
		/// <summary>SegundoApellido column; NULL if there is none.</summary>
		public string? SegundoApellido { get; set; }
	}
}
