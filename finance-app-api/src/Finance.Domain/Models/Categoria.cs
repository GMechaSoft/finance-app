using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// What the money of a note was spent on or came from, in broad terms (home, studies…). Each user has their own.
	/// A category with notes is not deleted, only deactivated: it stays on them but cannot be chosen again.
	/// </summary>
	public class Categoria : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NombreLongitudMinima = 2;
		/// <summary>Maximum length of the name.</summary>
		public const int NombreLongitudMaxima = 50;

		/// <summary>Categories a user receives when registering. They are ordinary ones: they can be renamed, deactivated or deleted.</summary>
		public static readonly IReadOnlyList<string> NombresIniciales = ["Hogar", "Servicios", "Crédito", "Tarjeta", "Estudios", "Deducciones"];

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>User that owns the category. It never changes.</summary>
		public Guid UsuarioId { get; private set; }
		/// <summary>Name, unique within its user.</summary>
		public string Nombre { get; private set; }
		/// <summary>Whether it can be chosen for a note.</summary>
		public bool EsActiva { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>Creates a new active one. A missing or blank required value is a validation error.</summary>
		public Categoria(Guid? usuarioId, string? nombre)
		{
			nombre = nombre.TrimToNull();

			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear)
				.AddRequiredValidation(usuarioId, MensajesDeValidacion.DatoRequerido, nameof(UsuarioId),
					(s, valor) => s.AddValidation(valor != Guid.Empty, MensajesDeValidacion.ValorNoValido, nameof(UsuarioId)));
			ValidarNombre(set, nombre).ValidateAndThrow();

			UsuarioId = Validated.Required(usuarioId);
			Nombre = Validated.Required(nombre);
			EsActiva = true;
		}

		/// <summary>Rehydrates a stored one without validating. Only for the data-layer mappers.</summary>
		public Categoria(Guid id, Guid usuarioId, string nombre, bool esActiva)
		{
			Id = id;
			UsuarioId = usuarioId;
			Nombre = nombre;
			EsActiva = esActiva;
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
		public void Activar() => EsActiva = true;

		/// <summary>Stops it from being chosen. The notes that already use it keep it.</summary>
		public void Desactivar() => EsActiva = false;

		private static ValidationSet ValidarNombre(ValidationSet set, string? nombre)
			=> set.AddRequiredValidation(nombre, MensajesDeValidacion.DatoRequerido, nameof(Nombre), (s, valor) => s.AddLengthBetweenValidation(
				valor, NombreLongitudMinima, NombreLongitudMaxima, MensajesDeValidacion.RangoCaracteres, nameof(Nombre), NombreLongitudMinima, NombreLongitudMaxima));
	}
}
