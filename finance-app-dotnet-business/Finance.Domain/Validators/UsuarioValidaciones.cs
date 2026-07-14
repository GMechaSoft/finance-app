using Clean.Sdk.Domain.Validations;
using Finance.Domain.Models;
using System.Text.RegularExpressions;

namespace Finance.Domain.Validators
{
	public static class UsuarioValidaciones
	{
		public static ValidationSet ValidarNuevoRegistro(this Usuario usuario)
		{
			ValidationSet validationSet = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);

			validationSet
				.AddIsNotEmptyOrWhiteSpaceValidation(usuario.Nombre,
					MensajesDeValidacion.DatoRequerido, nameof(usuario.Nombre))
				.AddLengthBetweenValidation(usuario.Nombre, UsuarioParametros.NameMinLength, UsuarioParametros.NameMaxLength,
					MensajesDeValidacion.RangoCaracteres, nameof(usuario.Nombre), UsuarioParametros.NameMinLength, UsuarioParametros.NameMaxLength)
				.AddValidation(usuario.Nombre,
					nombre => Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$"),
					"El nombre solo puede contener letras y espacios.", nameof(usuario.Nombre))
				.AddIsNotEmptyOrWhiteSpaceValidation(usuario.NombreUsuario,
					MensajesDeValidacion.DatoRequerido, nameof(usuario.NombreUsuario))
				.AddLengthBetweenValidation(usuario.NombreUsuario, UsuarioParametros.UserNameMinLength, UsuarioParametros.UserNameMaxLength,
					MensajesDeValidacion.RangoCaracteres, nameof(usuario.NombreUsuario), UsuarioParametros.UserNameMinLength, UsuarioParametros.UserNameMaxLength)
				.AddIsNotEmptyOrWhiteSpaceValidation(usuario.Email,
					MensajesDeValidacion.DatoRequerido, nameof(usuario.Email))
				.AddValidation(usuario.Email,
					email => Regex.IsMatch(email, @"^\S+@\S+\.\S+$"),
					"El formato del email no es válido.", nameof(usuario.Email))
				.AddIsNotEmptyOrWhiteSpaceValidation(usuario.Contrasenia,
					MensajesDeValidacion.DatoRequerido, nameof(usuario.Contrasenia))
				.AddValidation(usuario.Contrasenia,
					contrasenia => contrasenia.Length == UsuarioParametros.PasswordHashLength,
					"La contraseña debe ser un hash SHA256 de 64 caracteres.", nameof(usuario.Contrasenia));

			return validationSet;
		}

		public static ValidationSet ValidarActualizacion(this Usuario usuario)
		{
			ValidationSet validationResult = usuario.ValidarNuevoRegistro();
			validationResult.SetErrorMessage(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(usuario.Id,
					id => id != Guid.Empty, string.Format(MensajesDeValidacion.DatoRequerido, nameof(usuario.Id)));
			return validationResult;
		}
	}
}
