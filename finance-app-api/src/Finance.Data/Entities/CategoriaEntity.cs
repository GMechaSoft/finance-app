using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table of categories. The provider layer configures it with the constants of <see cref="Domain.Models.Categoria"/>.</summary>
	public sealed class CategoriaEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>UsuarioId column: owner.</summary>
		public Guid UsuarioId { get; set; }
		/// <summary>Nombre column.</summary>
		public required string Nombre { get; set; }
		/// <summary>EsActiva column.</summary>
		public bool EsActiva { get; set; }
	}
}
