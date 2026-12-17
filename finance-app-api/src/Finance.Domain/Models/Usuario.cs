using System.Text.RegularExpressions;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// User of the application.
	/// </summary>
	public class Usuario : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NombreLongitudMinima = 2;
		/// <summary>Maximum length of the name.</summary>
		public const int NombreLongitudMaxima = 50;
		/// <summary>Minimum length of the user name.</summary>
		public const int NombreUsuarioLongitudMinima = 3;
		/// <summary>Maximum length of the user name.</summary>
		public const int NombreUsuarioLongitudMaxima = 30;
		/// <summary>Maximum length of the email.</summary>
		public const int EmailLongitudMaxima = 100;
		/// <summary>Maximum length of the password hash (see <see cref="IHasherProvider"/>).</summary>
		public const int ContraseniaHashLongitudMaxima = IHasherProvider.MaxHashLength;

		private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$", RegexOptions.Compiled);
		private static readonly Regex FormatoEmail = new(@"^\S+@\S+\.\S+$", RegexOptions.Compiled);

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Name of the person.</summary>
		public string Nombre { get; private set; }
		/// <summary>Name used to sign in.</summary>
		public string NombreUsuario { get; private set; }
		/// <summary>Email.</summary>
		public string Email { get; private set; }
		/// <summary>Hash of the password (<see cref="IHasherProvider.Hash"/>), never the plaintext password.</summary>
		public string Contrasenia { get; private set; }
		/// <summary>Whether the user can sign in.</summary>
		public bool EsActivo { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new, active user. Validates all the data as a creation: a missing value
		/// (<see langword="null"/> or blank) is a validation error.
		/// </summary>
		public Usuario(string? nombre, string? nombreUsuario, string? email, string? contrasenia)
		{
			nombre = nombre.TrimToNull();
			nombreUsuario = NormalizarIdentificador(nombreUsuario);
			email = NormalizarIdentificador(email);
			contrasenia = contrasenia.TrimToNull();

			ValidarCreacion(nombre, nombreUsuario, email, contrasenia).ValidateAndThrow();

			Nombre = Validated.Required(nombre);
			NombreUsuario = Validated.Required(nombreUsuario);
			Email = Validated.Required(email);
			Contrasenia = Validated.Required(contrasenia);
			EsActivo = true;
		}

		/// <summary>
		/// Rehydrates a stored user. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
		/// </summary>
		public Usuario(Guid id, string nombre, string nombreUsuario, string email, string contrasenia, bool esActivo)
		{
			Id = id;
			Nombre = nombre;
			NombreUsuario = nombreUsuario;
			Email = email;
			Contrasenia = contrasenia;
			EsActivo = esActivo;
		}

		/// <summary>
		/// Updates the editable data. Validates as an update and only the data that changes.
		/// If something is not valid, nothing changes.
		/// </summary>
		public void Actualizar(string? nombre, string? nombreUsuario, string? email)
		{
			nombre = nombre.TrimToNull();
			nombreUsuario = NormalizarIdentificador(nombreUsuario);
			email = NormalizarIdentificador(email);

			ValidarActualizacion(this, nombre, nombreUsuario, email).ValidateAndThrow();

			Nombre = Validated.Required(nombre);
			NombreUsuario = Validated.Required(nombreUsuario);
			Email = Validated.Required(email);
		}

		/// <summary>Allows the user to sign in.</summary>
		public void Activar() => EsActivo = true;

		/// <summary>Prevents the user from signing in.</summary>
		public void Desactivar() => EsActivo = false;

		private static ValidationSet ValidarCreacion(string? nombre, string? nombreUsuario, string? email, string? contrasenia)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarNombre(set, nombre);
			ValidarNombreUsuario(set, nombreUsuario);
			ValidarEmail(set, email);
			ValidarContrasenia(set, contrasenia);
			return set;
		}

		private static ValidationSet ValidarActualizacion(Usuario actual, string? nombre, string? nombreUsuario, string? email)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Nombre, nombre, set => ValidarNombre(set, nombre))
				.IfChanged(actual.NombreUsuario, nombreUsuario, set => ValidarNombreUsuario(set, nombreUsuario))
				.IfChanged(actual.Email, email, set => ValidarEmail(set, email));
		}

		private static ValidationSet ValidarNombre(ValidationSet set, string? nombre)
			=> set.AddRequiredValidation(nombre, MensajesDeValidacion.DatoRequerido, nameof(Nombre), (s, valor) => s
				.AddLengthBetweenValidation(valor, NombreLongitudMinima, NombreLongitudMaxima,
					MensajesDeValidacion.RangoCaracteres, nameof(Nombre), NombreLongitudMinima, NombreLongitudMaxima)
				.AddValidation(SoloLetras.IsMatch(valor), MensajesDeValidacion.SoloLetras, nameof(Nombre)));

		private static ValidationSet ValidarNombreUsuario(ValidationSet set, string? nombreUsuario)
			=> set.AddRequiredValidation(nombreUsuario, MensajesDeValidacion.DatoRequerido, nameof(NombreUsuario), (s, valor) => s
				.AddLengthBetweenValidation(valor, NombreUsuarioLongitudMinima, NombreUsuarioLongitudMaxima,
					MensajesDeValidacion.RangoCaracteres, nameof(NombreUsuario), NombreUsuarioLongitudMinima, NombreUsuarioLongitudMaxima)
				// Without '@' a login identifier is unambiguous: either a user name or an email (see EsEmail).
				.AddValidation(!EsEmail(valor), MensajesDeValidacion.FormatoInvalido, nameof(NombreUsuario)));

		private static ValidationSet ValidarEmail(ValidationSet set, string? email)
			=> set.AddRequiredValidation(email, MensajesDeValidacion.DatoRequerido, nameof(Email), (s, valor) => s
				.AddValidation(valor.Length <= EmailLongitudMaxima, MensajesDeValidacion.LongitudMaxima, nameof(Email), EmailLongitudMaxima)
				.AddValidation(FormatoEmail.IsMatch(valor), MensajesDeValidacion.FormatoInvalido, nameof(Email)));

		private static ValidationSet ValidarContrasenia(ValidationSet set, string? contrasenia)
			=> set.AddRequiredValidation(contrasenia, MensajesDeValidacion.DatoRequerido, nameof(Contrasenia), (s, valor) => s
				.AddValidation(valor.Length <= ContraseniaHashLongitudMaxima,
					MensajesDeValidacion.HashInvalido, nameof(Contrasenia), ContraseniaHashLongitudMaxima));

		/// <summary>
		/// Normalizes the user name or the email: no surrounding spaces and in lowercase.
		/// So uniqueness does not depend on the collation of each database (SQL Server ignores case
		/// by default, PostgreSQL does not). Use it to search by those fields too.
		/// </summary>
		/// <param name="valor">User name or email as received.</param>
		/// <returns>The normalized value; <see langword="null"/> if there is no value (null or blank).</returns>
		public static string? NormalizarIdentificador(string? valor) => valor.TrimToNull()?.ToLowerInvariant();

		/// <summary>
		/// Tells whether a login identifier is an email rather than a user name: user names never contain '@'.
		/// </summary>
		public static bool EsEmail(string identificador) => identificador.Contains('@');
	}
}
