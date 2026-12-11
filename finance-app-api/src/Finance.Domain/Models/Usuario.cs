using System.Text.RegularExpressions;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Usuario de la aplicación.
	/// </summary>
	public class Usuario : IDomainModel
	{
		/// <summary>Longitud mínima del nombre.</summary>
		public const int NombreLongitudMinima = 2;
		/// <summary>Longitud máxima del nombre.</summary>
		public const int NombreLongitudMaxima = 50;
		/// <summary>Longitud mínima del nombre de usuario.</summary>
		public const int NombreUsuarioLongitudMinima = 3;
		/// <summary>Longitud máxima del nombre de usuario.</summary>
		public const int NombreUsuarioLongitudMaxima = 30;
		/// <summary>Longitud máxima del email.</summary>
		public const int EmailLongitudMaxima = 100;
		/// <summary>Longitud máxima del hash de la contraseña (ver <see cref="IHasherProvider"/>).</summary>
		public const int ContraseniaHashLongitudMaxima = IHasherProvider.MaxHashLength;

		private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$", RegexOptions.Compiled);
		private static readonly Regex FormatoEmail = new(@"^\S+@\S+\.\S+$", RegexOptions.Compiled);

		/// <summary>Identificador. Vacío hasta que la persistencia lo asigna.</summary>
		public Guid Id { get; private set; }
		/// <summary>Nombre de la persona.</summary>
		public string Nombre { get; private set; }
		/// <summary>Nombre con el que inicia sesión.</summary>
		public string NombreUsuario { get; private set; }
		/// <summary>Email.</summary>
		public string Email { get; private set; }
		/// <summary>Hash de la contraseña (<see cref="IHasherProvider.Hash"/>), nunca la contraseña en claro.</summary>
		public string Contrasenia { get; private set; }
		/// <summary>Indica si el usuario puede iniciar sesión.</summary>
		public bool EsActivo { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea un usuario nuevo y activo. Valida todos los datos como creación: un dato ausente
		/// (<see langword="null"/> o en blanco) es un error de validación.
		/// </summary>
		public Usuario(string nombre, string nombreUsuario, string email, string contrasenia)
		{
			nombre = Normalizar(nombre);
			nombreUsuario = NormalizarIdentificador(nombreUsuario);
			email = NormalizarIdentificador(email);
			contrasenia = Normalizar(contrasenia);

			ValidarCreacion(nombre, nombreUsuario, email, contrasenia).ValidateAndThrow();

			Nombre = nombre;
			NombreUsuario = nombreUsuario;
			Email = email;
			Contrasenia = contrasenia;
			EsActivo = true;
		}

		/// <summary>
		/// Rehidrata un usuario ya guardado. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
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
		/// Actualiza los datos editables. Valida como actualización y solo los datos que cambian.
		/// Si algo no es válido no cambia nada.
		/// </summary>
		public void Actualizar(string nombre, string nombreUsuario, string email)
		{
			nombre = Normalizar(nombre);
			nombreUsuario = NormalizarIdentificador(nombreUsuario);
			email = NormalizarIdentificador(email);

			ValidarActualizacion(this, nombre, nombreUsuario, email).ValidateAndThrow();

			Nombre = nombre;
			NombreUsuario = nombreUsuario;
			Email = email;
		}

		/// <summary>Permite al usuario iniciar sesión.</summary>
		public void Activar() => EsActivo = true;

		/// <summary>Impide al usuario iniciar sesión.</summary>
		public void Desactivar() => EsActivo = false;

		private static ValidationSet ValidarCreacion(string nombre, string nombreUsuario, string email, string contrasenia)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarNombre(set, nombre);
			ValidarNombreUsuario(set, nombreUsuario);
			ValidarEmail(set, email);
			ValidarContrasenia(set, contrasenia);
			return set;
		}

		private static ValidationSet ValidarActualizacion(Usuario actual, string nombre, string nombreUsuario, string email)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Nombre, nombre, set => ValidarNombre(set, nombre))
				.IfChanged(actual.NombreUsuario, nombreUsuario, set => ValidarNombreUsuario(set, nombreUsuario))
				.IfChanged(actual.Email, email, set => ValidarEmail(set, email));
		}

		private static ValidationSet ValidarNombre(ValidationSet set, string nombre)
		{
			if (nombre.Length == 0) return set.AddValidation(false, MensajesDeValidacion.DatoRequerido, nameof(Nombre));
			return set
				.AddLengthBetweenValidation(nombre, NombreLongitudMinima, NombreLongitudMaxima,
					MensajesDeValidacion.RangoCaracteres, nameof(Nombre), NombreLongitudMinima, NombreLongitudMaxima)
				.AddValidation(SoloLetras.IsMatch(nombre), MensajesDeValidacion.SoloLetras, nameof(Nombre));
		}

		private static ValidationSet ValidarNombreUsuario(ValidationSet set, string nombreUsuario)
		{
			if (nombreUsuario.Length == 0) return set.AddValidation(false, MensajesDeValidacion.DatoRequerido, nameof(NombreUsuario));
			return set
				.AddLengthBetweenValidation(nombreUsuario, NombreUsuarioLongitudMinima, NombreUsuarioLongitudMaxima,
					MensajesDeValidacion.RangoCaracteres, nameof(NombreUsuario), NombreUsuarioLongitudMinima, NombreUsuarioLongitudMaxima)
				// Without '@' a login identifier is unambiguous: either a user name or an email (see EsEmail).
				.AddValidation(!EsEmail(nombreUsuario), MensajesDeValidacion.FormatoInvalido, nameof(NombreUsuario));
		}

		private static ValidationSet ValidarEmail(ValidationSet set, string email)
		{
			if (email.Length == 0) return set.AddValidation(false, MensajesDeValidacion.DatoRequerido, nameof(Email));
			return set
				.AddValidation(email.Length <= EmailLongitudMaxima, MensajesDeValidacion.LongitudMaxima, nameof(Email), EmailLongitudMaxima)
				.AddValidation(FormatoEmail.IsMatch(email), MensajesDeValidacion.FormatoInvalido, nameof(Email));
		}

		private static ValidationSet ValidarContrasenia(ValidationSet set, string contrasenia)
		{
			if (contrasenia.Length == 0) return set.AddValidation(false, MensajesDeValidacion.DatoRequerido, nameof(Contrasenia));
			return set.AddValidation(contrasenia.Length <= ContraseniaHashLongitudMaxima,
				MensajesDeValidacion.HashInvalido, nameof(Contrasenia), ContraseniaHashLongitudMaxima);
		}

		private static string Normalizar(string? valor) => valor?.Trim() ?? string.Empty;

		/// <summary>
		/// Normaliza el nombre de usuario o el email: sin espacios alrededor y en minúsculas.
		/// Así la unicidad no depende de la intercalación de cada base de datos (SQL Server no distingue
		/// mayúsculas por defecto, PostgreSQL sí). Úsalo también para buscar por esos campos.
		/// </summary>
		/// <param name="valor">Nombre de usuario o email tal como llega.</param>
		/// <returns>El valor normalizado; <see langword="null"/> si no hay valor (nulo o en blanco).</returns>
		public static string NormalizarIdentificador(string? valor) => Normalizar(valor).ToLowerInvariant();

		/// <summary>
		/// Tells whether a login identifier is an email rather than a user name: user names never contain '@'.
		/// </summary>
		public static bool EsEmail(string identificador) => identificador.Contains('@');
	}
}
