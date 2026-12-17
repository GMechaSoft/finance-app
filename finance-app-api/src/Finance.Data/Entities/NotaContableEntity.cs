using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of notes. The provider layer configures its constraints with the constants of
	/// <see cref="NotaContable"/>.
	/// </summary>
	public sealed class NotaContableEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>Valor column.</summary>
		public decimal Valor { get; set; }
		/// <summary>Tipo column.</summary>
		public TipoNota Tipo { get; set; }
		/// <summary>Comentario column.</summary>
		public string? Comentario { get; set; }
		/// <summary>Fecha column.</summary>
		public DateOnly Fecha { get; set; }
		/// <summary>CuentaId column.</summary>
		public Guid CuentaId { get; set; }
		/// <summary>CategoriaId column; NULL if it is not classified.</summary>
		public Guid? CategoriaId { get; set; }
		/// <summary>ConceptoId column; NULL if it has none.</summary>
		public Guid? ConceptoId { get; set; }
		/// <summary>TransferenciaId column, the same in both notes of a transfer; NULL if it is not part of one.</summary>
		public Guid? TransferenciaId { get; set; }
		/// <summary>CuentaContraparteId column: account of the other note of the transfer; NULL if it is not part of one.</summary>
		public Guid? CuentaContraparteId { get; set; }
		/// <summary>NumeroCuotas column. The four columns of the instalment plan are NULL when the note has none.</summary>
		public int? NumeroCuotas { get; set; }
		/// <summary>TasaMensual column: percentage.</summary>
		public decimal? TasaMensual { get; set; }
		/// <summary>EsAvance column.</summary>
		public bool? EsAvance { get; set; }
		/// <summary>Radicado column; also NULL when the plan has no filing number.</summary>
		public string? Radicado { get; set; }
		/// <summary>InteresesDelCorte column: statement whose interest the note charges; NULL in any other note.</summary>
		public DateOnly? InteresesDelCorte { get; set; }
	}
}
