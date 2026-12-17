using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Detail of a <see cref="Categoria"/> (for example "Internet" in "Servicios"). It belongs to one category and never
	/// moves to another, so the notes that use both stay consistent. With notes it is not deleted, only deactivated.
	/// </summary>
	public class Concepto : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NombreLongitudMinima = 2;
		/// <summary>Maximum length of the name.</summary>
		public const int NombreLongitudMaxima = 50;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Category the concept belongs to. It never changes.</summary>
		public Guid CategoriaId { get; private set; }
		/// <summary>Name, unique within its category.</summary>
		public string Nombre { get; private set; }
		/// <summary>Whether it can be chosen for a note.</summary>
		public bool EsActivo { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>Creates a new active one. A missing or blank required value is a validation error.</summary>
		public Concepto(Guid? categoriaId, string? nombre)
		{
			nombre = nombre.TrimToNull();

			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear)
				.AddRequiredValidation(categoriaId, MensajesDeValidacion.DatoRequerido, nameof(CategoriaId),
					(s, valor) => s.AddValidation(valor != Guid.Empty, MensajesDeValidacion.ValorNoValido, nameof(CategoriaId)));
			ValidarNombre(set, nombre).ValidateAndThrow();

			CategoriaId = Validated.Required(categoriaId);
			Nombre = Validated.Required(nombre);
			EsActivo = true;
		}

		/// <summary>Rehydrates a stored one without validating. Only for the data-layer mappers.</summary>
		public Concepto(Guid id, Guid categoriaId, string nombre, bool esActivo)
		{
			Id = id;
			CategoriaId = categoriaId;
			Nombre = nombre;
			EsActivo = esActivo;
		}

		/// <summary>Renames it. If the name is invalid nothing changes.</summary>
		public void Actualizar(string? nombre)
		{
			nombre = nombre.TrimToNull();

			new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(Nombre, nombre, set => ValidarNombre(set, nombre))
				.ValidateAndThrow();

			Nombre = Validated.Required(nombre);
		}

		/// <summary>Lets it be chosen for notes.</summary>
		public void Activar() => EsActivo = true;

		/// <summary>Stops it from being chosen. The notes that already use it keep it.</summary>
		public void Desactivar() => EsActivo = false;

		private static ValidationSet ValidarNombre(ValidationSet set, string? nombre)
			=> set.AddRequiredValidation(nombre, MensajesDeValidacion.DatoRequerido, nameof(Nombre), (s, valor) => s.AddLengthBetweenValidation(
				valor, NombreLongitudMinima, NombreLongitudMaxima, MensajesDeValidacion.RangoCaracteres, nameof(Nombre), NombreLongitudMinima, NombreLongitudMaxima));
	}
}
