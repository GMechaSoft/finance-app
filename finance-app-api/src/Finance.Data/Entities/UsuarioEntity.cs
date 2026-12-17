using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of users. The provider layer configures its constraints (lengths, required columns, indexes)
	/// with the constants of <see cref="Domain.Models.Usuario"/>.
	/// </summary>
	public sealed class UsuarioEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>Nombre column.</summary>
		public required string Nombre { get; set; }
		/// <summary>NombreUsuario column.</summary>
		public required string NombreUsuario { get; set; }
		/// <summary>Email column.</summary>
		public required string Email { get; set; }
		/// <summary>Hash of the password (salted PBKDF2), never the plaintext password.</summary>
		public required string Contrasenia { get; set; }
		/// <summary>EsActivo column.</summary>
		public bool EsActivo { get; set; }
	}
}
