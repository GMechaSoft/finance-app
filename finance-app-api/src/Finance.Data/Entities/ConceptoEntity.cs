using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table of concepts. The provider layer configures it with the constants of <see cref="Domain.Models.Concepto"/>.</summary>
	public sealed class ConceptoEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>CategoriaId column: owner.</summary>
		public Guid CategoriaId { get; set; }
		/// <summary>Nombre column.</summary>
		public required string Nombre { get; set; }
		/// <summary>EsActivo column.</summary>
		public bool EsActivo { get; set; }
	}
}
