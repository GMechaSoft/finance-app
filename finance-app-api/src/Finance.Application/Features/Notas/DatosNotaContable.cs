using Finance.Domain.Models;

namespace Finance.Application.Features.Notas
{
	/// <summary>
	/// Note data received from the client. Any field may be missing (<see langword="null"/>): the validators and
	/// the domain report which ones are required, instead of the request carrying made-up defaults.
	/// </summary>
	public abstract record DatosNotaContable
	{
		/// <summary>Note id; only used to update (the route sets it), ignored on create.</summary>
		public Guid Id { get; init; }
		/// <summary>Amount (required): greater than zero, with at most two decimals.</summary>
		public decimal? Valor { get; init; }
		/// <summary>Credit or debit (required).</summary>
		public TipoNota? Tipo { get; init; }
		/// <summary>Date of the movement (required).</summary>
		public DateOnly? Fecha { get; init; }
		/// <summary>Comment (optional).</summary>
		public string? Comentario { get; init; }
		/// <summary>Account of the note (required on create); ignored on update, a note never moves to another account.</summary>
		public Guid? CuentaId { get; init; }
		/// <summary>Category (optional).</summary>
		public Guid? CategoriaId { get; init; }
		/// <summary>Concept (optional); it requires its category.</summary>
		public Guid? ConceptoId { get; init; }
	}
}
