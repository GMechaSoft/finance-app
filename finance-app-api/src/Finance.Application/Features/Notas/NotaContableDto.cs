using Finance.Domain.Models;

namespace Finance.Application.Features.Notas
{
	/// <summary>A stored note, as the API returns it.</summary>
	public sealed record NotaContableDto
	{
		/// <summary>Note id, assigned by persistence.</summary>
		public Guid Id { get; init; }
		/// <summary>Amount: greater than zero, with at most two decimals.</summary>
		public decimal Valor { get; init; }
		/// <summary>A credit adds the amount to the account balance; a debit subtracts it.</summary>
		public TipoNota Tipo { get; init; }
		/// <summary>Date of the movement.</summary>
		public DateOnly Fecha { get; init; }
		/// <summary>Comment; <see langword="null"/> if there is none.</summary>
		public string? Comentario { get; init; }
		/// <summary>Account the note belongs to.</summary>
		public Guid CuentaId { get; init; }
		/// <summary>Category; <see langword="null"/> if it is not classified.</summary>
		public Guid? CategoriaId { get; init; }
		/// <summary>Concept inside the category; <see langword="null"/> if it has none.</summary>
		public Guid? ConceptoId { get; init; }
		/// <summary>Same value in the two notes of a transfer; <see langword="null"/> if it is not part of one.</summary>
		public Guid? TransferenciaId { get; init; }
		/// <summary>Account of the other note of the transfer; <see langword="null"/> if it is not part of one.</summary>
		public Guid? CuentaContraparteId { get; init; }
		/// <summary>Instalments of a card purchase, which is always a debit; <see langword="null"/> in any other note.</summary>
		public int? NumeroCuotas { get; init; }
	}
}
