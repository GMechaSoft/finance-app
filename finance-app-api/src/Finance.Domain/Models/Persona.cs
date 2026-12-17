using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Account holder. Belongs to a <see cref="Usuario"/>, who manages the person together with their accounts
	/// and notes; a user can have several persons (for example, their family).
	/// </summary>
	public class Persona : IDomainModel
	{
		/// <summary>Maximum length of each name and surname.</summary>
		public const int NombreLongitudMaxima = 50;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>User that owns the person. It never changes.</summary>
		public Guid UsuarioId { get; private set; }
		/// <summary>First name.</summary>
		public string Nombre { get; private set; }
		/// <summary>Middle name; <see langword="null"/> if there is none.</summary>
		public string? SegundoNombre { get; private set; }
		/// <summary>First surname.</summary>
		public string PrimerApellido { get; private set; }
		/// <summary>Second surname; <see langword="null"/> if there is none.</summary>
		public string? SegundoApellido { get; private set; }
		/// <summary>Accounts of the person.</summary>
		public List<CuentaContable> Cuentas { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new person. Validates all the data as a creation: a missing required value
		/// (<see langword="null"/> or blank) is a validation error.
		/// </summary>
		public Persona(Guid usuarioId, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			nombre = nombre.TrimToNull();
			segundoNombre = segundoNombre.TrimToNull();
			primerApellido = primerApellido.TrimToNull();
			segundoApellido = segundoApellido.TrimToNull();

			ValidarCreacion(usuarioId, nombre, segundoNombre, primerApellido, segundoApellido).ValidateAndThrow();

			UsuarioId = usuarioId;
			Nombre = Validated.Required(nombre);
			SegundoNombre = segundoNombre;
			PrimerApellido = Validated.Required(primerApellido);
			SegundoApellido = segundoApellido;
			Cuentas = new List<CuentaContable>();
		}

		/// <summary>
		/// Rehydrates a stored person. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
		/// </summary>
		public Persona(Guid id, Guid usuarioId, string nombre, string? segundoNombre, string primerApellido, string? segundoApellido)
		{
			Id = id;
			UsuarioId = usuarioId;
			Nombre = nombre;
			SegundoNombre = segundoNombre;
			PrimerApellido = primerApellido;
			SegundoApellido = segundoApellido;
			Cuentas = new List<CuentaContable>();
		}

		/// <summary>
		/// Updates the names and surnames. Validates as an update and only the data that changes.
		/// If something is not valid, nothing changes.
		/// </summary>
		public void Actualizar(string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			nombre = nombre.TrimToNull();
			segundoNombre = segundoNombre.TrimToNull();
			primerApellido = primerApellido.TrimToNull();
			segundoApellido = segundoApellido.TrimToNull();

			ValidarActualizacion(this, nombre, segundoNombre, primerApellido, segundoApellido).ValidateAndThrow();

			Nombre = Validated.Required(nombre);
			SegundoNombre = segundoNombre;
			PrimerApellido = Validated.Required(primerApellido);
			SegundoApellido = segundoApellido;
		}

		private static ValidationSet ValidarCreacion(Guid usuarioId, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear)
				.AddValidation(usuarioId != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(UsuarioId));
			ValidarObligatorio(set, nombre, nameof(Nombre));
			ValidarOpcional(set, segundoNombre, nameof(SegundoNombre));
			ValidarObligatorio(set, primerApellido, nameof(PrimerApellido));
			ValidarOpcional(set, segundoApellido, nameof(SegundoApellido));
			return set;
		}

		private static ValidationSet ValidarActualizacion(Persona actual, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Nombre, nombre, set => ValidarObligatorio(set, nombre, nameof(Nombre)))
				.IfChanged(actual.SegundoNombre, segundoNombre, set => ValidarOpcional(set, segundoNombre, nameof(SegundoNombre)))
				.IfChanged(actual.PrimerApellido, primerApellido, set => ValidarObligatorio(set, primerApellido, nameof(PrimerApellido)))
				.IfChanged(actual.SegundoApellido, segundoApellido, set => ValidarOpcional(set, segundoApellido, nameof(SegundoApellido)));
		}

		private static ValidationSet ValidarObligatorio(ValidationSet set, string? valor, string campo)
			=> set.AddRequiredValidation(valor, MensajesDeValidacion.DatoRequerido, campo, (s, v) => ValidarLongitud(s, v, campo));

		private static ValidationSet ValidarOpcional(ValidationSet set, string? valor, string campo)
			=> set.IfPresent(valor, (s, v) => ValidarLongitud(s, v, campo));

		private static ValidationSet ValidarLongitud(ValidationSet set, string valor, string campo)
			=> set.AddValidation(valor.Length <= NombreLongitudMaxima, MensajesDeValidacion.LongitudMaxima, campo, NombreLongitudMaxima);
	}
}
