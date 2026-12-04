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
		public string Nombre { get; set; } = string.Empty;
		/// <summary>Columna NombreUsuario.</summary>
		public string NombreUsuario { get; set; } = string.Empty;
		/// <summary>Columna Email.</summary>
		public string Email { get; set; } = string.Empty;
		/// <summary>Hash de la contraseña (PBKDF2 con sal), nunca la contraseña en claro.</summary>
		public string Contrasenia { get; set; } = string.Empty;
		/// <summary>Columna EsActivo.</summary>
		public bool EsActivo { get; set; }
	}
}
