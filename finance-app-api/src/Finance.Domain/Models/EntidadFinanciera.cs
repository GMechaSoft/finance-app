using Finance.Domain.Sdk.Model;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Place where the money of an account is held: a bank, a digital wallet or cash. It is reference data shared by
	/// every user and stored by the migrations, so it only has the rehydrate constructor: the application never
	/// creates or edits one (see docs/adr/0013).
	/// </summary>
	public class EntidadFinanciera : IDomainModel
	{
		/// <summary>Maximum length of the name.</summary>
		public const int NombreLongitudMaxima = 60;

		/// <summary>Identifier: fixed, the same in every database.</summary>
		public Guid Id { get; private set; }
		/// <summary>Name shown to the user; unique in the catalog.</summary>
		public string Nombre { get; private set; }
		/// <summary>Bank, digital wallet, cash or other.</summary>
		public TipoEntidadFinanciera Tipo { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>Rehydrates a stored entity. Only for the data-layer mappers.</summary>
		public EntidadFinanciera(Guid id, string nombre, TipoEntidadFinanciera tipo)
		{
			Id = id;
			Nombre = nombre;
			Tipo = tipo;
		}
	}
}
