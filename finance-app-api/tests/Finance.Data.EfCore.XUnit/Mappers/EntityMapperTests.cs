using Finance.Data.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.XUnit.Mappers;

/// <summary>Modelo → entidad → modelo conserva todos los campos, incluido el Id.</summary>
public class EntityMapperTests
{
	private static readonly Guid Id = Guid.NewGuid();

	[Fact]
	public void UsuarioMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Usuario(Id, "Ana", "ana.perez", "ana@correo.com", "pbkdf2-sha256.1.c2FsdA==.aGFzaA==", esActivo: true);

		// Act
		var entity = UsuarioMapper.Instance.ToEntity(model);
		var result = UsuarioMapper.Instance.ToModel(entity);

		// Assert
		Assert.Equal(Id, entity.Id);
		Assert.Equal(model.Contrasenia, entity.Contrasenia);
		Assert.Equivalent(new { model.Id, model.Nombre, model.NombreUsuario, model.Email, model.Contrasenia, model.EsActivo },
			new { result.Id, result.Nombre, result.NombreUsuario, result.Email, result.Contrasenia, result.EsActivo });
	}

	[Fact]
	public void CuentaContableMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new CuentaContable(Id, "Ahorros", TipoCuenta.Debito, Guid.NewGuid(), 125.50m, 100m, Moneda.COP, Guid.NewGuid(), new DateOnly(2026, 11, 30), "obs");

		// Act
		var result = CuentaContableMapper.Instance.ToModel(CuentaContableMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(
			new { model.Id, model.Nombre, model.Tipo, model.PersonaId, model.Saldo, model.SaldoInicial, model.Moneda, model.IdEntidadFinanciera, model.FechaCorte, model.Observacion },
			new { result.Id, result.Nombre, result.Tipo, result.PersonaId, result.Saldo, result.SaldoInicial, result.Moneda, result.IdEntidadFinanciera, result.FechaCorte, result.Observacion });
	}

	[Fact]
	public void NotaContableMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new NotaContable(Id, 10.5m, TipoNota.Credito, new DateOnly(2026, 12, 1), null, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

		// Act
		var result = NotaContableMapper.Instance.ToModel(NotaContableMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(new { model.Id, model.Valor, model.Tipo, model.Fecha, model.Comentario, model.CuentaId, model.CategoriaId, model.ConceptoId, model.TransferenciaId, model.CuentaContraparteId },
			new { result.Id, result.Valor, result.Tipo, result.Fecha, result.Comentario, result.CuentaId, result.CategoriaId, result.ConceptoId, result.TransferenciaId, result.CuentaContraparteId });
	}

	[Fact]
	public void CategoriaMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Categoria(Id, Guid.NewGuid(), "Hogar", esActiva: true);

		// Act
		var result = CategoriaMapper.Instance.ToModel(CategoriaMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, model.UsuarioId, "Hogar", true), (result.Id, result.UsuarioId, result.Nombre, result.EsActiva));
	}

	[Fact]
	public void ConceptoMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Concepto(Id, Guid.NewGuid(), "Internet", esActivo: true);

		// Act
		var result = ConceptoMapper.Instance.ToModel(ConceptoMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, model.CategoriaId, "Internet", true), (result.Id, result.CategoriaId, result.Nombre, result.EsActivo));
	}

	[Fact]
	public void NotaContableMapper_WhenNoteIsAPurchase_ShouldKeepThePlan()
	{
		// Arrange
		var plan = new PlanDeCuotas(12, 2.1m, true, "R-1");
		var model = new NotaContable(Id, 10.5m, TipoNota.Debito, new DateOnly(2026, 12, 1), "Avance", Guid.NewGuid(), null, null, null, null, plan);

		// Act & Assert
		Assert.Equal(plan, NotaContableMapper.Instance.ToModel(NotaContableMapper.Instance.ToEntity(model)).PlanDeCuotas);
	}

	[Fact]
	public void NotaContableMapper_WhenNoteChargesInterest_ShouldKeepItsStatement()
	{
		// Arrange
		var corte = new DateOnly(2026, 12, 15);

		// Act & Assert
		Assert.Equal(corte, NotaContableMapper.Instance.ToModel(NotaContableMapper.Instance.ToEntity(NotaContable.DeIntereses(Id, corte, 8m))).InteresesDelCorte);
	}

	[Fact]
	public void TarjetaCreditoMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new TarjetaCredito(Id, 15, 5, 1000m, TasaInteres.DesdeMensualVencida(2.1m), TasaInteres.DesdeEfectivaAnual(30m));

		// Act
		var result = TarjetaCreditoMapper.Instance.ToModel(TarjetaCreditoMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, 15, 5, 1000m, 2.1m, 30m),
			(result.Id, result.DiaCorte, result.DiaLimitePago, result.Cupo, result.TasaCompras.MensualVencida, result.TasaAvances.EfectivaAnual));
	}

	[Fact]
	public void EntidadFinancieraMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new EntidadFinanciera(Id, "Nequi", TipoEntidadFinanciera.BilleteraDigital);

		// Act
		var result = EntidadFinancieraMapper.Instance.ToModel(EntidadFinancieraMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equal((Id, "Nequi", TipoEntidadFinanciera.BilleteraDigital), (result.Id, result.Nombre, result.Tipo));
	}

	[Fact]
	public void PersonaMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Persona(Id, Guid.NewGuid(), "Ana", "", "Pérez", "Gómez");

		// Act
		var result = PersonaMapper.Instance.ToModel(PersonaMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(new { model.Id, model.UsuarioId, model.Nombre, model.SegundoNombre, model.PrimerApellido, model.SegundoApellido },
			new { result.Id, result.UsuarioId, result.Nombre, result.SegundoNombre, result.PrimerApellido, result.SegundoApellido });
	}
}
