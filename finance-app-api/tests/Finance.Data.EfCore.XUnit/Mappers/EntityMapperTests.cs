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
		var model = new Usuario(Id, "Ana", "ana.perez", "ana@correo.com", new string('a', Usuario.ContraseniaHashLongitud), esActivo: true);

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
		var model = new CuentaContable(Id, "Ahorros", TipoCuenta.Debito, Guid.NewGuid(), 125.50m, Moneda.COP, Guid.NewGuid(), new DateTime(2026, 11, 30), "obs");

		// Act
		var result = CuentaContableMapper.Instance.ToModel(CuentaContableMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(
			new { model.Id, model.Nombre, model.Tipo, model.PersonaId, model.Saldo, model.Moneda, model.IdEntidadFinanciera, model.FechaCorte, model.Observacion },
			new { result.Id, result.Nombre, result.Tipo, result.PersonaId, result.Saldo, result.Moneda, result.IdEntidadFinanciera, result.FechaCorte, result.Observacion });
	}

	[Fact]
	public void NotaContableMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new NotaContable(Id, 10.5f, TipoNota.Credito, null, Guid.NewGuid());

		// Act
		var result = NotaContableMapper.Instance.ToModel(NotaContableMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(new { model.Id, model.Valor, model.Tipo, model.Comentario, model.CuentaId },
			new { result.Id, result.Valor, result.Tipo, result.Comentario, result.CuentaId });
	}

	[Fact]
	public void PersonaMapper_WhenRoundTripped_ShouldKeepAllFields()
	{
		// Arrange
		var model = new Persona(Id, "Ana", "", "Pérez", "Gómez");

		// Act
		var result = PersonaMapper.Instance.ToModel(PersonaMapper.Instance.ToEntity(model));

		// Assert
		Assert.Equivalent(new { model.Id, model.Nombre, model.SegundoNombre, model.PrimerApellido, model.SegundoApellido },
			new { result.Id, result.Nombre, result.SegundoNombre, result.PrimerApellido, result.SegundoApellido });
	}
}
