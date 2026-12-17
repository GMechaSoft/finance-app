using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>Table of the catalog of financial entities. The provider layer configures it with the constants of <see cref="EntidadFinanciera"/>.</summary>
	public sealed class EntidadFinancieraEntity : IDomainEntity
	{
		/// <summary>Id column: fixed by the seed.</summary>
		public Guid Id { get; set; }
		/// <summary>Nombre column.</summary>
		public required string Nombre { get; set; }
		/// <summary>Tipo column.</summary>
		public TipoEntidadFinanciera Tipo { get; set; }
	}
}
