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
	}
}
