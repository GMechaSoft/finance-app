using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Tabla de notas contables. Las restricciones se configuran en la capa del proveedor con las constantes de
	/// <see cref="NotaContable"/>.
	/// </summary>
	public sealed class NotaContableEntity : IDomainEntity
	{
		/// <summary>Columna Id.</summary>
		public Guid Id { get; set; }
		/// <summary>Columna Valor.</summary>
		public decimal Valor { get; set; }
		/// <summary>Columna Tipo.</summary>
		public TipoNota Tipo { get; set; }
		/// <summary>Columna Comentario.</summary>
		public string? Comentario { get; set; }
		/// <summary>Columna Fecha.</summary>
		public DateOnly Fecha { get; set; }
		/// <summary>Columna CuentaId.</summary>
		public Guid CuentaId { get; set; }
		/// <summary>Columna CategoriaId; NULL si no está clasificada.</summary>
		public Guid? CategoriaId { get; set; }
		/// <summary>Columna ConceptoId; NULL si no tiene.</summary>
		public Guid? ConceptoId { get; set; }
		/// <summary>Columna TransferenciaId, igual en las dos notas de una transferencia; NULL si no es parte de una.</summary>
		public Guid? TransferenciaId { get; set; }
		/// <summary>Columna CuentaContraparteId: cuenta de la otra nota de la transferencia; NULL si no es parte de una.</summary>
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
