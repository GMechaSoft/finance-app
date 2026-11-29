using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// Validaciones iniciales del usuario, antes de construir el modelo. Usan los mismos límites que
	/// <see cref="Usuario"/>; el dominio vuelve a validar y además comprueba lo que solo él sabe (solo letras, hash).
	/// La política de la contraseña en claro vive aquí: el dominio solo recibe su hash.
	/// </summary>
	public class UsuarioValidationRule : AbstractValidator<UsuarioDto>
	{
		/// <summary>Solo comprueba que lleguen usuario y contraseña (inicio de sesión).</summary>
		public static readonly string VALIDAR_CREDENCIALES = "VALIDAR_CREDENCIALES";
		/// <summary>Política de la contraseña en claro.</summary>
		public static readonly string CONTRASENIA = "CONTRASENIA";

		/// <summary>Longitud mínima de la contraseña en claro.</summary>
		public const int ContraseniaLongitudMinima = 10;
		/// <summary>Longitud máxima de la contraseña en claro.</summary>
		public const int ContraseniaLongitudMaxima = 20;

		/// <summary>Define los RuleSets del usuario.</summary>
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
					.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreUsuarioRango, Usuario.NombreUsuarioLongitudMinima, Usuario.NombreUsuarioLongitudMaxima));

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

			RuleSet(VALIDAR_CREDENCIALES, () =>
			{
				RuleFor(n => n.UserName)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.UserName)));

				RuleFor(n => n.Contrasenia)
					.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Contrasenia)));
			});

			RuleSet(ValidationRuleSets.PARA_CREAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: CONTRASENIA);
			});

			// Igual que Usuario.Actualizar: la contraseña no se edita aquí.
			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			});
		}
	}
}
