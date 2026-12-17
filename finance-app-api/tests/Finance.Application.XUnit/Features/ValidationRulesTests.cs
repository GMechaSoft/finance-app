using Finance.Application.Features.Categorias;
using Finance.Application.Features.Conceptos;
using Finance.Application.Features.CuentasContables;
using Finance.Application.Features.Notas;
using Finance.Application.Features.Personas;
using Finance.Application.Features.Compras;
using Finance.Application.Features.Tarjetas;
using Finance.Application.Features.Transferencias;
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

	private static RegistrarCuentaContableCommand Cuenta(string nombre) => Cuenta<RegistrarCuentaContableCommand>(nombre);

	private static T Cuenta<T>(string nombre) where T : DatosCuentaContable, new() => new()
	{
		Nombre = nombre,
		Tipo = TipoCuenta.Debito,
		PersonaId = Guid.NewGuid(),
		Saldo = 0m,
		Moneda = Moneda.COP,
		IdEntidadFinanciera = Guid.NewGuid(),
		FechaCorte = new DateOnly(2026, 11, 30)
	};

	[Fact]
	public void CuentaContable_WhenNombreExceedsDomainLimit_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new CuentaContableValidationRules(), Cuenta(new string('a', CuentaContable.NombreLongitudMaxima + 1)), ValidationRuleSets.PARA_CREAR);

		// Assert: antes las reglas estaban fuera de los RuleSets y no se ejecutaban.
		Assert.Contains(nameof(DatosCuentaContable.Nombre), errores);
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
		var nota = new RegistrarNotaContableCommand { Valor = 10, Tipo = TipoNota.Debito, Fecha = new DateOnly(2026, 12, 1), CuentaId = Guid.NewGuid(), Comentario = null };

		// Act & Assert
		Assert.Empty(Errores(new NotaContableValidationRules(), nota, ValidationRuleSets.PARA_CREAR));
	}

	[Fact]
	public void NotaContable_WhenFechaIsMissing_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new NotaContableValidationRules(),
			new RegistrarNotaContableCommand { Valor = 10, Tipo = TipoNota.Debito, CuentaId = Guid.NewGuid() }, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(new[] { nameof(DatosNotaContable.Fecha) }, errores);
	}

	[Fact]
	public void NotaContable_WhenValorIsNotPositive_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new NotaContableValidationRules(), new RegistrarNotaContableCommand { Valor = 0, CuentaId = Guid.NewGuid() }, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Contains(nameof(DatosNotaContable.Valor), errores);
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

	[Fact]
	public void CuentaContable_WhenParaModificar_ShouldIgnoreSaldoAndPersona()
	{
		// Arrange: CuentaContable.Actualizar receives neither the owner nor the balance.
		var dto = Cuenta<ActualizarCuentaContableCommand>("Cuenta principal") with { Id = Guid.NewGuid(), PersonaId = null, Saldo = null };

		// Act & Assert
		Assert.Empty(Errores(new CuentaContableValidationRules(), dto, ValidationRuleSets.PARA_MODIFICAR));
	}

	[Fact]
	public void CuentaContable_WhenOpeningBalanceIsNegative_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new CuentaContableValidationRules(), Cuenta("Cuenta principal") with { Saldo = -1m }, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Contains(nameof(DatosCuentaContable.Saldo), errores);
	}

	[Theory]
	[InlineData(TipoCuenta.Credito)]
	[InlineData(TipoCuenta.Deuda)]
	public void CuentaContable_WhenLiabilityOpensWithDebt_ShouldPassParaCrear(TipoCuenta tipo)
	{
		// Act & Assert: a negative balance of a liability is what is owed.
		Assert.Empty(Errores(new CuentaContableValidationRules(), Cuenta("Tarjeta visa") with { Tipo = tipo, Saldo = -300m }, ValidationRuleSets.PARA_CREAR));
	}

	[Fact]
	public void Persona_WhenOptionalNamesAreMissing_ShouldPassParaCrear()
	{
		// Arrange
		var dto = new RegistrarPersonaCommand { Nombre = "Ana", PrimerApellido = "Perez" };

		// Act & Assert
		Assert.Empty(Errores(new PersonaValidationRules(), dto, ValidationRuleSets.PARA_CREAR));
	}

	[Fact]
	public void Persona_WhenRequiredNamesAreMissingOrTooLong_ShouldFailParaCrear()
	{
		// Arrange
		var dto = new RegistrarPersonaCommand { Nombre = " ", PrimerApellido = "Perez", SegundoApellido = new string('a', Domain.Models.Persona.NombreLongitudMaxima + 1) };

		// Act
		var errores = Errores(new PersonaValidationRules(), dto, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(new[] { nameof(DatosPersona.Nombre), nameof(DatosPersona.SegundoApellido) }, errores);
	}

	[Fact]
	public void Persona_WhenParaModificarWithoutId_ShouldFail()
	{
		// Act
		var errores = Errores(new PersonaValidationRules(), new ActualizarPersonaCommand { Nombre = "Ana", PrimerApellido = "Perez" }, ValidationRuleSets.PARA_MODIFICAR);

		// Assert
		Assert.Contains(nameof(DatosPersona.Id), errores);
	}

	[Fact]
	public void CuentaContable_WhenRequiredValuesAreMissing_ShouldReportEachOneParaCrear()
	{
		// Arrange: missing values arrive as null; none of them may turn into a default (Moneda 0 is USD).
		var dto = new RegistrarCuentaContableCommand { Nombre = "Cuenta principal" };

		// Act
		var errores = Errores(new CuentaContableValidationRules(), dto, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(
			new[]
			{
				nameof(DatosCuentaContable.Tipo), nameof(DatosCuentaContable.Moneda), nameof(DatosCuentaContable.IdEntidadFinanciera),
				nameof(DatosCuentaContable.FechaCorte), nameof(DatosCuentaContable.PersonaId), nameof(DatosCuentaContable.Saldo)
			},
			errores);
	}

	[Fact]
	public void NotaContable_WhenValorAndTipoAreMissing_ShouldFailParaCrear()
	{
		// Act
		var errores = Errores(new NotaContableValidationRules(),
			new RegistrarNotaContableCommand { Fecha = new DateOnly(2026, 12, 1), CuentaId = Guid.NewGuid() }, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(new[] { nameof(DatosNotaContable.Valor), nameof(DatosNotaContable.Tipo) }, errores);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(" ")]
	[InlineData("a")]
	public void Categoria_WhenNombreIsInvalid_ShouldFailParaCrear(string? nombre)
	{
		// Act
		var errores = Errores(new CategoriaValidationRules(), new RegistrarCategoriaCommand { Nombre = nombre }, ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Contains(nameof(DatosCategoria.Nombre), errores);
	}

	[Fact]
	public void Concepto_WhenCategoriaIsMissing_ShouldFailOnlyParaCrear()
	{
		// Act
		var alCrear = Errores(new ConceptoValidationRules(), new RegistrarConceptoCommand { Nombre = "Internet" }, ValidationRuleSets.PARA_CREAR);
		var alModificar = Errores(new ConceptoValidationRules(), new ActualizarConceptoCommand { Id = Guid.NewGuid(), Nombre = "Internet" }, ValidationRuleSets.PARA_MODIFICAR);

		// Assert: a concept never changes its category, so an update does not ask for it.
		Assert.Equal(new[] { nameof(DatosConcepto.CategoriaId) }, alCrear);
		Assert.Empty(alModificar);
	}

	[Fact]
	public void Transferencia_WhenEverythingIsMissing_ShouldReportEachRequiredField()
	{
		// Act
		var errores = Errores(new TransferenciaValidationRules(), new TransferirCommand(), ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(
			new[] { nameof(TransferirCommand.CuentaOrigenId), nameof(TransferirCommand.CuentaDestinoId), nameof(TransferirCommand.Valor), nameof(TransferirCommand.Fecha) },
			errores.Distinct());
	}

	[Fact]
	public void TarjetaCredito_WhenEverythingIsMissing_ShouldReportEachRequiredField()
	{
		// Act
		var errores = Errores(new TarjetaCreditoValidationRules(), new GuardarTarjetaCreditoCommand(), ValidationRuleSets.PARA_CREAR);

		// Assert
		Assert.Equal(
			new[] { nameof(GuardarTarjetaCreditoCommand.DiaCorte), nameof(GuardarTarjetaCreditoCommand.DiaLimitePago), nameof(GuardarTarjetaCreditoCommand.Cupo), nameof(GuardarTarjetaCreditoCommand.TasaCompras), nameof(GuardarTarjetaCreditoCommand.TasaAvances) },
			errores.Distinct());
	}

	[Fact]
	public void Compra_WhenEverythingIsMissing_ShouldReportRequiredFieldsButNotTheRate()
	{
		// Act
		var errores = Errores(new CompraValidationRules(), new RegistrarCompraCommand(), ValidationRuleSets.PARA_CREAR);

		// Assert: the rate is taken from the card.
		Assert.Equal(
			new[] { nameof(RegistrarCompraCommand.Valor), nameof(RegistrarCompraCommand.Fecha), nameof(RegistrarCompraCommand.Descripcion), nameof(RegistrarCompraCommand.NumeroCuotas), nameof(RegistrarCompraCommand.EsAvance), nameof(RegistrarCompraCommand.CuentaId) },
			errores.Distinct());
	}
}
