using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// First validation of a user, before building the model. It uses the same limits as
	/// <see cref="Usuario"/>; the domain validates again and also checks what only it knows (letters only, hash).
	/// The policy of the plaintext password lives here: the domain only receives its hash.
	/// </summary>
	public class UsuarioValidationRule : AbstractValidator<UsuarioDto>
	{
		/// <summary>Policy of the plaintext password.</summary>
		public static readonly string CONTRASENIA = "CONTRASENIA";

		/// <summary>Minimum length of the plaintext password.</summary>
		public const int ContraseniaLongitudMinima = 10;
		/// <summary>Maximum length of the plaintext password.</summary>
		public const int ContraseniaLongitudMaxima = 20;

		/// <summary>Defines the RuleSets of the user.</summary>
		public UsuarioValidationRule()
		{
			RuleSet(ValidationRuleSets.SOLO_ID, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Id)));
			});

			RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
			{
				RuleFor(n => n.Name)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Name)))
					.Length(Usuario.NombreLongitudMinima, Usuario.NombreLongitudMaxima)
					.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreRango, Usuario.NombreLongitudMinima, Usuario.NombreLongitudMaxima));

				RuleFor(n => n.UserName)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.UserName)))
					.Length(Usuario.NombreUsuarioLongitudMinima, Usuario.NombreUsuarioLongitudMaxima)
					.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreUsuarioRango, Usuario.NombreUsuarioLongitudMinima, Usuario.NombreUsuarioLongitudMaxima))
					.Must(userName => userName is null || !Usuario.EsEmail(userName))
					.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.FormatoInvalido, nameof(x.UserName)));

				RuleFor(n => n.Email)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Email)))
					.MaximumLength(Usuario.EmailLongitudMaxima)
					.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nameof(x.Email), Usuario.EmailLongitudMaxima))
					.EmailAddress().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.FormatoInvalido, nameof(x.Email)));
			});

			RuleSet(CONTRASENIA, () =>
			{
				RuleFor(n => n.Contrasenia)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Contrasenia)))
					.Length(ContraseniaLongitudMinima, ContraseniaLongitudMaxima)
					.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.ContraseniaRango, ContraseniaLongitudMinima, ContraseniaLongitudMaxima));
			});

			RuleSet(ValidationRuleSets.PARA_CREAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: CONTRASENIA);
			});

			// Same as Usuario.Actualizar: the password is not edited here.
			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			});
		}
	}
}
