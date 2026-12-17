using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table with the data that only credit cards have, 1:1 with the accounts table.</summary>
	public sealed class TarjetaCreditoEntity : IDomainEntity
	{
		/// <summary>CuentaId column: primary key and foreign key to the account.</summary>
		public Guid Id { get; set; }
		/// <summary>DiaCorte column.</summary>
		public int DiaCorte { get; set; }
		/// <summary>DiaLimitePago column.</summary>
		public int DiaLimitePago { get; set; }
		/// <summary>Cupo column.</summary>
		public decimal Cupo { get; set; }
		/// <summary>TasaComprasEa column: effective annual percentage.</summary>
		public decimal TasaComprasEa { get; set; }
		/// <summary>TasaAvancesEa column: effective annual percentage.</summary>
		public decimal TasaAvancesEa { get; set; }
	}
}
