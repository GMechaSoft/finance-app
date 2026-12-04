using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Finance.Data.EfCore.XUnit.Configurations;

/// <summary>El esquema de EF usa las mismas restricciones que valida el dominio.</summary>
public class ContextoPrincipalModelTests
{
	private sealed class TestContext : ContextoPrincialEf<TestContext>
	{
		public TestContext() : base(new DbContextOptionsBuilder<TestContext>().UseInMemoryDatabase(nameof(ContextoPrincipalModelTests)).Options)
		{
		}
	}

	private static readonly IModel Model = new TestContext().Model;

	private static IProperty Property<TEntity>(string name)
		=> Model.FindEntityType(typeof(TEntity))!.FindProperty(name)!;

	public static TheoryData<Type, string, int, bool> Strings => new()
	{
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.Nombre), Usuario.NombreLongitudMaxima, false },
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.NombreUsuario), Usuario.NombreUsuarioLongitudMaxima, false },
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.Email), Usuario.EmailLongitudMaxima, false },
		{ typeof(UsuarioEntity), nameof(UsuarioEntity.Contrasenia), Usuario.ContraseniaHashLongitudMaxima, false },
		{ typeof(PersonaEntity), nameof(PersonaEntity.Nombre), Persona.NombreLongitudMaxima, false },
		{ typeof(PersonaEntity), nameof(PersonaEntity.SegundoNombre), Persona.NombreLongitudMaxima, false },
		{ typeof(PersonaEntity), nameof(PersonaEntity.PrimerApellido), Persona.NombreLongitudMaxima, false },
		{ typeof(PersonaEntity), nameof(PersonaEntity.SegundoApellido), Persona.NombreLongitudMaxima, false },
		{ typeof(CuentaContableEntity), nameof(CuentaContableEntity.Nombre), CuentaContable.NombreLongitudMaxima, false },
		{ typeof(CuentaContableEntity), nameof(CuentaContableEntity.Observacion), CuentaContable.ObservacionLongitudMaxima, false },
		{ typeof(NotaContableEntity), nameof(NotaContableEntity.Comentario), NotaContable.ComentarioLongitudMaxima, true },
	};

	[Theory]
	[MemberData(nameof(Strings))]
	public void Model_WhenStringColumnIsConfigured_ShouldMatchDomainLimits(Type entity, string property, int maxLength, bool nullable)
	{
		// Act
		IProperty column = Model.FindEntityType(entity)!.FindProperty(property)!;

		// Assert
		Assert.Equal(maxLength, column.GetMaxLength());
		Assert.Equal(nullable, column.IsNullable);
	}

	[Fact]
	public void Model_WhenUsuarioIsConfigured_ShouldHaveUniqueUserNameAndEmail()
	{
		// Arrange
		IEntityType usuario = Model.FindEntityType(typeof(UsuarioEntity))!;

		// Act
		var unique = usuario.GetIndexes().Where(x => x.IsUnique).Select(x => x.Properties.Single().Name).ToArray();

		// Assert
		Assert.Contains(nameof(UsuarioEntity.NombreUsuario), unique);
		Assert.Contains(nameof(UsuarioEntity.Email), unique);
		// The encoded PBKDF2 hash has a variable length.
		Assert.NotEqual(true, Property<UsuarioEntity>(nameof(UsuarioEntity.Contrasenia)).IsFixedLength());
	}

	[Fact]
	public void Model_WhenPersonaIsConfigured_ShouldBelongToUsuarioWithRestrictedDelete()
	{
		// Act
		IForeignKey owner = Model.FindEntityType(typeof(PersonaEntity))!.GetForeignKeys()
			.Single(fk => fk.PrincipalEntityType.ClrType == typeof(UsuarioEntity));

		// Assert
		Assert.Equal(nameof(PersonaEntity.UsuarioId), owner.Properties.Single().Name);
		Assert.True(owner.IsRequired);
		Assert.Equal(DeleteBehavior.Restrict, owner.DeleteBehavior);
	}

	[Fact]
	public void Model_WhenAuditableEntityIsConfigured_ShouldHaveAuditShadowPropertiesOnlyThere()
	{
		// Assert
		Assert.NotNull(Model.FindEntityType(typeof(CuentaContableEntity))!.FindProperty(IEfDbContext.SAVE_DATE_PROPERTY_NAME));
		Assert.Null(Model.FindEntityType(typeof(UsuarioEntity))!.FindProperty(IEfDbContext.SAVE_DATE_PROPERTY_NAME));
	}
}
