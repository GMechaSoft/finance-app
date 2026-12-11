using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Tabla de usuarios. Las restricciones (longitudes, obligatorios, índices) se configuran en la capa
	/// del proveedor con las constantes de <see cref="Domain.Models.Usuario"/>.
	/// </summary>
	public sealed class UsuarioEntity : IDomainEntity
	{
		/// <summary>Columna Id.</summary>
		public Guid Id { get; set; }
		/// <summary>Columna Nombre.</summary>
		public required string Nombre { get; set; }
		/// <summary>Columna NombreUsuario.</summary>
		public required string NombreUsuario { get; set; }
		/// <summary>Columna Email.</summary>
		public required string Email { get; set; }
		/// <summary>Hash de la contraseña (PBKDF2 con sal), nunca la contraseña en claro.</summary>
		public required string Contrasenia { get; set; }
		/// <summary>Columna EsActivo.</summary>
		public bool EsActivo { get; set; }
	}
}
