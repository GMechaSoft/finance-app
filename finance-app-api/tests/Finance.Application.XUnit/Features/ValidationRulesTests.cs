using Finance.Application.Features.CuentasContables;
using Finance.Application.Features.Notas;
using Finance.Application.Features.Usuarios;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.XUnit.Features;

/// <summary>Las reglas de Application usan los límites del dominio y se ejecutan con su RuleSet.</summary>
public class ValidationRulesTests
{
	private static string[] Errores<T>(IValidator<T> validator, T instance, string ruleSet)
		=> validator.Validate(instance, options => options.IncludeRuleSets(ruleSet))
			.Errors.Select(x => x.PropertyName).ToArray();

	private static CuentaContableDto Cuenta(string nombre) => new()
	{
		Nombre = nombre,
		Tipo = TipoCuenta.Debito,
		PersonaId = Guid.NewGuid(),
		IdEntidadFinanciera = Guid.NewGuid(),
		FechaCorte = new DateOnly(2026, 11, 30),
		Observacion = string.Empty
	};

	[Fact]
	public void CuentaContable_WhenNombreExceedsDomainLimit_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new CuentaContableValidationRules(), Cuenta(new string('a', CuentaContable.NombreLongitudMaxima + 1)), ValidationRuleSets.PARA_CREAR);

		// Assert: antes las reglas estaban fuera de los RuleSets y no se ejecutaban.
		Assert.Contains(nameof(CuentaContableDto.Nombre), errores);
	}

	[Fact]
	public void CuentaContable_WhenDtoIsValid_ShouldPassParaCrear()
	{
		// Act & Assert
		Assert.Empty(Errores(new CuentaContableValidationRules(), Cuenta(new string('a', CuentaContable.NombreLongitudMaxima)), ValidationRuleSets.PARA_CREAR));
	}

	[Fact]
	public void NotaContable_WhenComentarioIsMissing_ShouldPassParaCrear()
	{
		// Arrange: el comentario es opcional en el dominio.
		var nota = new NotaContableDto { Valor = 10, Tipo = TipoNota.Debito, CuentaId = Guid.NewGuid(), Comentario = null };

		// Act & Assert
		Assert.Empty(Errores(new NotaContableValrul(), nota, ValidationRuleSets.PARA_CREAR));
	}

	[Fact]
	public void NotaContable_WhenValorIsNotPositive_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new NotaContableValrul(), new NotaContableDto { Valor = 0, CuentaId = Guid.NewGuid() }, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Contains(nameof(NotaContableDto.Valor), errores);
	}

	[Theory]
	[InlineData(Usuario.NombreUsuarioLongitudMinima, true)]
	[InlineData(Usuario.NombreUsuarioLongitudMaxima, true)]
	[InlineData(Usuario.NombreUsuarioLongitudMaxima + 1, false)]
	public void Usuario_WhenUserNameLengthIsChecked_ShouldMatchDomainLimits(int longitud, bool valido)
	{
		// Arrange
		var dto = new UsuarioDto { Name = "Ana Perez", UserName = new string('a', longitud), Email = "ana@example.com", Contrasenia = "clave-segura" };

		// Act
		var errores = Errores(new UsuarioValidationRule(), dto, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(valido, !errores.Contains(nameof(UsuarioDto.UserName)));
	}

	[Fact]
	public void Usuario_WhenParaModificar_ShouldNotRequirePassword()
	{
		// Arrange: Usuario.Actualizar no recibe la contraseña.
		var dto = new UsuarioDto { Id = Guid.NewGuid(), Name = "Ana Perez", UserName = "anaperez", Email = "ana@example.com" };

		// Act & Assert
		Assert.Empty(Errores(new UsuarioValidationRule(), dto, ValidationRuleSets.PARA_MODIFICAR));
	}
}
