using Finance.Data.EfCore.Configurations;
using Finance.Data.EfCore.Repositories;
using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;
using Finance.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.XUnit.Services;

/// <summary>
/// Domain services over the real EF repositories (InMemory provider): the note and the account balance
/// are stored in the same unit of work, the delete rules protect the financial history, and a user
/// only reaches its own persons, accounts and notes.
/// </summary>
public sealed class DomainServicesTests : IDisposable
{
	private sealed class TestContext : ContextoPrincialEf<TestContext>
	{
		public TestContext(string database)
			: base(new DbContextOptionsBuilder<TestContext>().UseInMemoryDatabase(database).Options)
		{
		}
	}

	private sealed class NullLoggerService : ILoggerService
	{
		public void LogInformation(string message) { }
		public void LogWarning(string message) { }
		public void LogError(string message, Exception? ex = null) { }
		public void LogCritical(string message, Exception? ex = null) { }
	}

	/// <summary>Reversible and fast: the real hasher is tested on its own.</summary>
	private sealed class FakeHasher : IHasherProvider
	{
		public string Hash(string password) => "h:" + password;
		public bool Verify(string password, string hash) => hash == "h:" + password;
	}

	/// <summary>One request scope: a context and the services built on it.</summary>
	private sealed class Scope : IDisposable
	{
		private readonly TestContext _context;

		public Scope(string database)
		{
			_context = new TestContext(database);
			// Stores the seed (catalog of financial entities), as the startup does.
			_context.Database.EnsureCreated();
			var clock = new Lazy<IDateTimeProvider>(() => new TestClock());
			var logger = new NullLoggerService();
			var personas = new PersonaRepository(_context, clock);
			var cuentas = new CuentaContableRepository(_context, clock);
			var notas = new NotaContableRepository(_context, clock);
			var entidades = new EntidadFinancieraRepository(_context);
			var categorias = new CategoriaRepository(_context, clock);
			var conceptos = new ConceptoRepository(_context, clock);
			Categorias = new CategoriaService(categorias, conceptos, notas, logger);
			Conceptos = new ConceptoService(categorias, conceptos, notas, logger);
			var tarjetas = new TarjetaCreditoRepository(_context, clock);
			Tarjetas = new TarjetaCreditoService(cuentas, tarjetas, logger);
			Personas = new PersonaService(personas, cuentas, logger);
			Cuentas = new CuentaContableService(cuentas, personas, notas, entidades, tarjetas, logger);
			Entidades = new EntidadFinancieraService(entidades, logger);
			Notas = new NotaContableService(notas, cuentas, categorias, conceptos, logger);
			Compras = new CompraTarjetaService(Tarjetas, Notas, logger);
			Extractos = new ExtractoTarjetaService(Tarjetas, Notas, logger);
			Usuarios = new UsuarioService(new UsuarioRepository(_context, clock), categorias, new FakeHasher(), logger);
		}

		public PersonaService Personas { get; }
		public CuentaContableService Cuentas { get; }
		public NotaContableService Notas { get; }
		public CategoriaService Categorias { get; }
		public ConceptoService Conceptos { get; }
		public TarjetaCreditoService Tarjetas { get; }
		public CompraTarjetaService Compras { get; }
		public ExtractoTarjetaService Extractos { get; }
		public EntidadFinancieraService Entidades { get; }
		public UsuarioService Usuarios { get; }

		public void Dispose() => _context.Dispose();
	}

	private static readonly DateOnly Hoy = new(2026, 12, 3);
	private static readonly Guid EntidadId = CatalogoEntidadesFinancieras.Entidades[0].Id;
	private static readonly Guid OtraEntidadId = CatalogoEntidadesFinancieras.OtraEntidadId;
	private readonly Guid _usuario = Guid.NewGuid();
	private readonly Guid _otroUsuario = Guid.NewGuid();
	private readonly string _database = Guid.NewGuid().ToString();
	private readonly Scope _scope;

	public DomainServicesTests()
	{
		_scope = new Scope(_database);
	}

	public void Dispose() => _scope.Dispose();

	/// <summary>Reads what was stored, through a new context, as the next request would.</summary>
	private async Task<decimal> SaldoGuardadoAsync(Guid cuentaId)
	{
		using var scope = new Scope(_database);
		return (await scope.Cuentas.ObtenerPorIdAsync(_usuario, cuentaId)).Saldo;
	}

	private async Task<CuentaContable> CuentaConSaldoAsync(decimal saldo, Guid? usuarioId = null, TipoCuenta tipo = TipoCuenta.Debito)
	{
		Guid dueno = usuarioId ?? _usuario;
		Persona persona = await _scope.Personas.RegistrarAsync(new Persona(dueno, "Ana", "", "Perez", ""));
		return await _scope.Cuentas.RegistrarAsync(dueno, new CuentaContable(
			"Cuenta principal", tipo, persona.Id, saldo, Moneda.COP, EntidadId, new DateOnly(2026, 11, 30), ""));
	}

	private static NotaContable Nota(decimal valor, TipoNota tipo, Guid cuentaId, DateOnly? fecha = null, string? comentario = null)
		=> new(valor, tipo, fecha ?? Hoy, comentario, cuentaId);

	[Fact]
	public async Task RegistrarNota_WhenCredit_ShouldStoreNoteAndIncreaseBalance()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);

		// Act
		NotaContable nota = await _scope.Notas.RegistrarAsync(_usuario, Nota(50m, TipoNota.Credito, cuenta.Id, comentario: "Salario"));

		// Assert
		Assert.NotEqual(Guid.Empty, nota.Id);
		Assert.Equal(150m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task RegistrarNota_WhenDebitExceedsBalance_ShouldStoreNothing()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);

		// Act
		await Assert.ThrowsAsync<ValidationSetException>(() =>
			_scope.Notas.RegistrarAsync(_usuario, Nota(200m, TipoNota.Debito, cuenta.Id)));

		// Assert
		Assert.Empty(await _scope.Notas.ListarAsync(_usuario, cuenta.Id));
		Assert.Equal(100m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task RegistrarNota_WhenCreditCardPurchaseExceedsBalance_ShouldStoreDebt()
	{
		// Arrange
		CuentaContable tarjeta = await CuentaConSaldoAsync(0m, tipo: TipoCuenta.Credito);

		// Act
		await _scope.Notas.RegistrarAsync(_usuario, Nota(75m, TipoNota.Debito, tarjeta.Id));

		// Assert
		Assert.Equal(-75m, await SaldoGuardadoAsync(tarjeta.Id));
	}

	[Fact]
	public async Task RegistrarNota_WhenAccountDoesNotExist_ShouldThrowNotFound()
	{
		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() =>
			_scope.Notas.RegistrarAsync(_usuario, Nota(10m, TipoNota.Credito, Guid.NewGuid())));
	}

	[Fact]
	public async Task ActualizarNota_WhenDebitBecomesCredit_ShouldReplaceItsEffectOnBalance()
	{
		// Arrange: 100 - 30 = 70.
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		NotaContable nota = await _scope.Notas.RegistrarAsync(_usuario, Nota(30m, TipoNota.Debito, cuenta.Id));

		// Act
		NotaContable actualizada = await _scope.Notas.ActualizarAsync(_usuario, nota.Id, 20m, TipoNota.Credito, Hoy.AddDays(-1), "Corregida", null, null);

		// Assert: 70 + 30 + 20.
		Assert.Equal(TipoNota.Credito, actualizada.Tipo);
		Assert.Equal(Hoy.AddDays(-1), actualizada.Fecha);
		Assert.Equal(120m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task EliminarNota_WhenItExists_ShouldDeleteItAndRestoreBalance()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		NotaContable nota = await _scope.Notas.RegistrarAsync(_usuario, Nota(40m, TipoNota.Debito, cuenta.Id));

		// Act
		await _scope.Notas.EliminarAsync(_usuario, nota.Id);

		// Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notas.ObtenerPorIdAsync(_usuario, nota.Id));
		Assert.Equal(100m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task ListarNotas_WhenAccountHasNotes_ShouldReturnNewestFirst()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		await _scope.Notas.RegistrarAsync(_usuario, Nota(1m, TipoNota.Credito, cuenta.Id, Hoy.AddDays(-2)));
		await _scope.Notas.RegistrarAsync(_usuario, Nota(2m, TipoNota.Credito, cuenta.Id, Hoy));
		await _scope.Notas.RegistrarAsync(_usuario, Nota(3m, TipoNota.Credito, cuenta.Id, Hoy.AddDays(-1)));

		// Act
		NotaContable[] notas = await _scope.Notas.ListarAsync(_usuario, cuenta.Id);

		// Assert
		Assert.Equal(new[] { Hoy, Hoy.AddDays(-1), Hoy.AddDays(-2) }, notas.Select(n => n.Fecha));
	}

	[Fact]
	public async Task RecalcularSaldo_WhenStoredBalanceDrifted_ShouldRestoreOpeningPlusNotes()
	{
		// Arrange: 100 + 50 - 30 = 120, then a lost update leaves 999 in the table.
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		await _scope.Notas.RegistrarAsync(_usuario, Nota(50m, TipoNota.Credito, cuenta.Id));
		await _scope.Notas.RegistrarAsync(_usuario, Nota(30m, TipoNota.Debito, cuenta.Id));
		using (var context = new TestContext(_database))
		{
			(await context.CuentasContables.SingleAsync(c => c.Id == cuenta.Id)).Saldo = 999m;
			await context.SaveChangesAsync();
		}

		// Act
		using var scope = new Scope(_database);
		CuentaContable recalculada = await scope.Cuentas.RecalcularSaldoAsync(_usuario, cuenta.Id);

		// Assert
		Assert.Equal(120m, recalculada.Saldo);
		Assert.Equal(120m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task RecalcularSaldo_WhenAccountBelongsToAnotherUser_ShouldThrowNotFound()
	{
		// Arrange
		CuentaContable ajena = await CuentaConSaldoAsync(100m, _otroUsuario);

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.RecalcularSaldoAsync(_usuario, ajena.Id));
	}

	[Fact]
	public async Task EliminarCuenta_WhenItHasNotes_ShouldThrowConflict()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		await _scope.Notas.RegistrarAsync(_usuario, Nota(10m, TipoNota.Credito, cuenta.Id));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Cuentas.EliminarAsync(_usuario, cuenta.Id));
	}

	[Fact]
	public async Task EliminarCuenta_WhenItHasNoNotes_ShouldDeleteIt()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);

		// Act
		await _scope.Cuentas.EliminarAsync(_usuario, cuenta.Id);

		// Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.ObtenerPorIdAsync(_usuario, cuenta.Id));
	}

	[Fact]
	public async Task EliminarPersona_WhenItHasAccounts_ShouldThrowConflict()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(0m);

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Personas.EliminarAsync(_usuario, cuenta.PersonaId));
	}

	[Fact]
	public async Task RegistrarCuenta_WhenPersonDoesNotExist_ShouldThrowNotFound()
	{
		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.RegistrarAsync(_usuario, new CuentaContable(
			"Cuenta principal", TipoCuenta.Debito, Guid.NewGuid(), 0m, Moneda.COP, EntidadId, new DateOnly(2026, 11, 30), "")));
	}

	[Fact]
	public async Task ActualizarCuenta_WhenDataIsValid_ShouldKeepOwnerAndBalance()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);

		// Act
		await _scope.Cuentas.ActualizarAsync(_usuario, cuenta.Id, "Cuenta ahorros", TipoCuenta.Inversion, Moneda.USD, OtraEntidadId, new DateOnly(2026, 12, 15), "");

		// Assert
		using var scope = new Scope(_database);
		CuentaContable guardada = await scope.Cuentas.ObtenerPorIdAsync(_usuario, cuenta.Id);
		Assert.Equal("Cuenta ahorros", guardada.Nombre);
		Assert.Equal(cuenta.PersonaId, guardada.PersonaId);
		Assert.Equal(OtraEntidadId, guardada.IdEntidadFinanciera);
		Assert.Equal(100m, guardada.Saldo);
	}

	[Fact]
	public async Task ListarCuentas_WhenPersonIsGiven_ShouldReturnOnlyItsAccounts()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(0m);
		await CuentaConSaldoAsync(0m);

		// Act
		CuentaContable[] cuentas = await _scope.Cuentas.ListarAsync(_usuario, cuenta.PersonaId);

		// Assert
		Assert.Equal(cuenta.Id, Assert.Single(cuentas).Id);
	}

	[Fact]
	public async Task Listar_WhenAnotherUserHasData_ShouldReturnOnlyOwnData()
	{
		// Arrange
		CuentaContable propia = await CuentaConSaldoAsync(100m);
		CuentaContable ajena = await CuentaConSaldoAsync(100m, _otroUsuario);
		await _scope.Notas.RegistrarAsync(_usuario, Nota(1m, TipoNota.Credito, propia.Id));
		await _scope.Notas.RegistrarAsync(_otroUsuario, Nota(1m, TipoNota.Credito, ajena.Id));

		// Act
		Persona[] personas = await _scope.Personas.ListarAsync(_usuario);
		CuentaContable[] cuentas = await _scope.Cuentas.ListarAsync(_usuario);
		NotaContable[] notas = await _scope.Notas.ListarAsync(_usuario);

		// Assert
		Assert.Equal(propia.PersonaId, Assert.Single(personas).Id);
		Assert.Equal(propia.Id, Assert.Single(cuentas).Id);
		Assert.Equal(propia.Id, Assert.Single(notas).CuentaId);
	}

	[Fact]
	public async Task Operaciones_WhenDataBelongsToAnotherUser_ShouldThrowNotFoundAndChangeNothing()
	{
		// Arrange
		CuentaContable ajena = await CuentaConSaldoAsync(100m, _otroUsuario);
		NotaContable notaAjena = await _scope.Notas.RegistrarAsync(_otroUsuario, Nota(10m, TipoNota.Debito, ajena.Id));

		// Act & Assert: every use case answers as if the data did not exist.
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Personas.ObtenerPorIdAsync(_usuario, ajena.PersonaId));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.ObtenerPorIdAsync(_usuario, ajena.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.ListarAsync(_usuario, ajena.PersonaId));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.RegistrarAsync(_usuario, new CuentaContable(
			"Cuenta intrusa", TipoCuenta.Debito, ajena.PersonaId, 0m, Moneda.COP, EntidadId, Hoy, "")));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.EliminarAsync(_usuario, ajena.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notas.ListarAsync(_usuario, ajena.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notas.RegistrarAsync(_usuario, Nota(500m, TipoNota.Credito, ajena.Id)));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notas.ActualizarAsync(_usuario, notaAjena.Id, 1m, TipoNota.Credito, Hoy, null, null, null));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Notas.EliminarAsync(_usuario, notaAjena.Id));

		using var scope = new Scope(_database);
		Assert.Equal(90m, (await scope.Cuentas.ObtenerPorIdAsync(_otroUsuario, ajena.Id)).Saldo);
		Assert.Single(await scope.Notas.ListarAsync(_otroUsuario, ajena.Id));
	}

	[Fact]
	public async Task ListarEntidades_WhenCatalogIsSeeded_ShouldReturnBanksWalletsAndCashOrderedByTypeAndName()
	{
		// Act
		EntidadFinanciera[] entidades = await _scope.Entidades.ListarAsync();

		// Assert
		Assert.Equal(Enum.GetValues<TipoEntidadFinanciera>(), entidades.Select(e => e.Tipo).Distinct());
		Assert.Equal(entidades.OrderBy(e => e.Tipo).ThenBy(e => e.Nombre).Select(e => e.Id), entidades.Select(e => e.Id));
		Assert.Contains(entidades, e => e is { Nombre: "Bancolombia", Tipo: TipoEntidadFinanciera.Banco });
		Assert.Contains(entidades, e => e is { Nombre: "Nequi", Tipo: TipoEntidadFinanciera.BilleteraDigital });
		Assert.Contains(entidades, e => e is { Nombre: "Efectivo", Tipo: TipoEntidadFinanciera.Efectivo });
	}

	[Fact]
	public async Task RegistrarCuenta_WhenEntityIsNotInCatalog_ShouldThrowNotFoundAndStoreNothing()
	{
		// Arrange
		Persona persona = await _scope.Personas.RegistrarAsync(new Persona(_usuario, "Ana", null, "Perez", null));

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.RegistrarAsync(_usuario, new CuentaContable(
			"Cuenta principal", TipoCuenta.Debito, persona.Id, 0m, Moneda.COP, Guid.NewGuid(), Hoy, null)));
		Assert.Empty(await _scope.Cuentas.ListarAsync(_usuario));
	}

	[Fact]
	public async Task ActualizarCuenta_WhenNewEntityIsNotInCatalog_ShouldThrowNotFoundAndChangeNothing()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Cuentas.ActualizarAsync(
			_usuario, cuenta.Id, "Cuenta ahorros", TipoCuenta.Debito, Moneda.COP, Guid.NewGuid(), Hoy, null));
		using var scope = new Scope(_database);
		CuentaContable guardada = await scope.Cuentas.ObtenerPorIdAsync(_usuario, cuenta.Id);
		Assert.Equal("Cuenta principal", guardada.Nombre);
		Assert.Equal(EntidadId, guardada.IdEntidadFinanciera);
	}

	[Theory]
	[InlineData("anaperez")]
	[InlineData(" AnaPerez ")]
	[InlineData("ANA@example.com")]
	public async Task Autenticar_WhenCredentialsAreValid_ShouldReturnUser(string identificador)
	{
		// Arrange
		Usuario registrado = await _scope.Usuarios.RegistrarUsuarioAsync(new Usuario("Ana Perez", "anaperez", "ana@example.com", "h:clave-segura"));

		// Act
		Usuario usuario = await _scope.Usuarios.AutenticarAsync(identificador, "clave-segura");

		// Assert
		Assert.Equal(registrado.Id, usuario.Id);
	}

	[Theory]
	[InlineData("anaperez", "otra-clave")]
	[InlineData("nadie", "clave-segura")]
	[InlineData("", "clave-segura")]
	[InlineData("anaperez", "")]
	public async Task Autenticar_WhenCredentialsAreWrong_ShouldThrowUnauthorizedWithSameMessage(string identificador, string contrasenia)
	{
		// Arrange
		await _scope.Usuarios.RegistrarUsuarioAsync(new Usuario("Ana Perez", "anaperez", "ana@example.com", "h:clave-segura"));

		// Act
		var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => _scope.Usuarios.AutenticarAsync(identificador, contrasenia));

		// Assert: the message does not tell whether the user exists.
		Assert.Equal("Usuario o contraseña incorrectos", exception.Message);
	}

	[Fact]
	public async Task Autenticar_WhenUserIsInactive_ShouldThrowUnauthorized()
	{
		// Arrange
		Usuario registrado = await _scope.Usuarios.RegistrarUsuarioAsync(new Usuario("Ana Perez", "anaperez", "ana@example.com", "h:clave-segura"));
		using (var context = new TestContext(_database))
		{
			await new UsuarioRepository(context, new Lazy<IDateTimeProvider>(() => new TestClock())).DeshabilitarAsync(registrado.Id);
		}

		// Act & Assert
		await Assert.ThrowsAsync<UnauthorizedException>(() => _scope.Usuarios.AutenticarAsync("anaperez", "clave-segura"));
	}

	[Fact]
	public async Task RegistrarUsuario_WhenStored_ShouldReceiveInitialCategories()
	{
		// Act
		Usuario usuario = await _scope.Usuarios.RegistrarUsuarioAsync(new Usuario("Ana", "ana.perez", "ana@correo.com", new string('a', 64)));

		// Assert
		using var scope = new Scope(_database);
		Categoria[] categorias = await scope.Categorias.ListarAsync(usuario.Id);
		Assert.Equal(Categoria.NombresIniciales.Order(), categorias.Select(x => x.Nombre).Order());
		Assert.All(categorias, x => Assert.True(x.EsActiva));
		Assert.Empty(await scope.Categorias.ListarAsync(_usuario));
	}

	[Fact]
	public async Task Categoria_WhenRenamedAndDeactivated_ShouldStoreBothChanges()
	{
		// Arrange
		Categoria categoria = await _scope.Categorias.RegistrarAsync(new Categoria(_usuario, "Hogar"));

		// Act
		await _scope.Categorias.ActualizarAsync(_usuario, categoria.Id, "hogar");
		await _scope.Categorias.CambiarEstadoAsync(_usuario, categoria.Id, activar: false);

		// Assert: changing only the case of its own name is not a duplicate.
		using var scope = new Scope(_database);
		Categoria guardada = Assert.Single(await scope.Categorias.ListarAsync(_usuario));
		Assert.Equal(("hogar", false), (guardada.Nombre, guardada.EsActiva));
	}

	[Fact]
	public async Task RegistrarCategoria_WhenNameIsTaken_ShouldThrowConflictOnlyForTheSameUser()
	{
		// Arrange
		await _scope.Categorias.RegistrarAsync(new Categoria(_usuario, "Viajes"));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Categorias.RegistrarAsync(new Categoria(_usuario, "VIAJES")));
		Assert.NotEqual(Guid.Empty, (await _scope.Categorias.RegistrarAsync(new Categoria(_otroUsuario, "Viajes"))).Id);
	}

	[Fact]
	public async Task RegistrarConcepto_WhenNameIsTaken_ShouldThrowConflictOnlyInTheSameCategory()
	{
		// Arrange
		(Categoria categoria, _) = await ClasificacionAsync(_usuario, "Hogar", "Arriendo");

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Conceptos.RegistrarAsync(_usuario, new Concepto(categoria.Id, "arriendo")));
		(Categoria otra, Concepto repetido) = await ClasificacionAsync(_usuario, "Oficina", "Arriendo");
		Assert.Equal(repetido.Id, Assert.Single(await _scope.Conceptos.ListarAsync(_usuario, otra.Id)).Id);
		Assert.Equal(2, (await _scope.Conceptos.ListarAsync(_usuario)).Length);
	}

	[Fact]
	public async Task EliminarCategoria_WhenItHasNotes_ShouldThrowConflictAndAllowDeactivating()
	{
		// Arrange
		(Categoria categoria, Concepto concepto) = await ClasificacionAsync(_usuario, "Servicios", "Internet");
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		await _scope.Notas.RegistrarAsync(_usuario, new NotaContable(10m, TipoNota.Debito, Hoy, null, cuenta.Id, categoria.Id, concepto.Id));

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Categorias.EliminarAsync(_usuario, categoria.Id));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Conceptos.EliminarAsync(_usuario, concepto.Id));
		Assert.False((await _scope.Categorias.CambiarEstadoAsync(_usuario, categoria.Id, activar: false)).EsActiva);
	}

	[Fact]
	public async Task EliminarCategoria_WhenItHasNoNotes_ShouldDeleteItWithItsConcepts()
	{
		// Arrange
		(Categoria categoria, _) = await ClasificacionAsync(_usuario, "Servicios", "Internet");

		// Act
		await _scope.Categorias.EliminarAsync(_usuario, categoria.Id);

		// Assert
		using var scope = new Scope(_database);
		Assert.Empty(await scope.Categorias.ListarAsync(_usuario));
		Assert.Empty(await scope.Conceptos.ListarAsync(_usuario));
	}

	[Fact]
	public async Task RegistrarNota_WhenClassificationIsInvalid_ShouldStoreNothing()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		(Categoria categoria, Concepto concepto) = await ClasificacionAsync(_usuario, "Servicios", "Internet");
		(Categoria otra, Concepto deOtra) = await ClasificacionAsync(_usuario, "Estudios", "Libros");
		(Categoria ajena, _) = await ClasificacionAsync(_otroUsuario, "Servicios", "Internet");
		await _scope.Categorias.CambiarEstadoAsync(_usuario, otra.Id, activar: false);
		await _scope.Conceptos.CambiarEstadoAsync(_usuario, concepto.Id, activar: false);
		Task Registrar(Guid? categoriaId, Guid? conceptoId)
			=> _scope.Notas.RegistrarAsync(_usuario, new NotaContable(10m, TipoNota.Debito, Hoy, null, cuenta.Id, categoriaId, conceptoId));

		// Act & Assert: concept of another category, inactive category, inactive concept, another user's category.
		await Assert.ThrowsAsync<ValidationSetException>(() => Registrar(categoria.Id, deOtra.Id));
		await Assert.ThrowsAsync<ValidationSetException>(() => Registrar(otra.Id, null));
		await Assert.ThrowsAsync<ValidationSetException>(() => Registrar(categoria.Id, concepto.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => Registrar(ajena.Id, null));
		Assert.Empty(await _scope.Notas.ListarAsync(_usuario, cuenta.Id));
		Assert.Equal(100m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task ActualizarNota_WhenItsCategoryWasDeactivated_ShouldKeepItAndRejectItOnOtherNotes()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(100m);
		(Categoria categoria, Concepto concepto) = await ClasificacionAsync(_usuario, "Servicios", "Internet");
		NotaContable clasificada = await _scope.Notas.RegistrarAsync(_usuario, new NotaContable(10m, TipoNota.Debito, Hoy, null, cuenta.Id, categoria.Id, concepto.Id));
		NotaContable sinClasificar = await _scope.Notas.RegistrarAsync(_usuario, Nota(5m, TipoNota.Debito, cuenta.Id));
		await _scope.Categorias.CambiarEstadoAsync(_usuario, categoria.Id, activar: false);

		// Act
		NotaContable corregida = await _scope.Notas.ActualizarAsync(_usuario, clasificada.Id, 20m, TipoNota.Debito, Hoy, null, categoria.Id, concepto.Id);

		// Assert
		Assert.Equal((categoria.Id, concepto.Id), (corregida.CategoriaId, corregida.ConceptoId));
		await Assert.ThrowsAsync<ValidationSetException>(() =>
			_scope.Notas.ActualizarAsync(_usuario, sinClasificar.Id, 5m, TipoNota.Debito, Hoy, null, categoria.Id, null));
		Assert.Equal(75m, await SaldoGuardadoAsync(cuenta.Id));
	}

	[Fact]
	public async Task Clasificacion_WhenItBelongsToAnotherUser_ShouldThrowNotFound()
	{
		// Arrange
		(Categoria ajena, Concepto conceptoAjeno) = await ClasificacionAsync(_otroUsuario, "Servicios", "Internet");

		// Act & Assert
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Categorias.ActualizarAsync(_usuario, ajena.Id, "Robada"));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Categorias.CambiarEstadoAsync(_usuario, ajena.Id, activar: false));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Categorias.EliminarAsync(_usuario, ajena.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Conceptos.RegistrarAsync(_usuario, new Concepto(ajena.Id, "Luz")));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Conceptos.ListarAsync(_usuario, ajena.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Conceptos.ActualizarAsync(_usuario, conceptoAjeno.Id, "Robado"));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Conceptos.EliminarAsync(_usuario, conceptoAjeno.Id));
		Assert.Empty(await _scope.Conceptos.ListarAsync(_usuario));
	}

	private async Task<(Categoria Categoria, Concepto Concepto)> ClasificacionAsync(Guid usuarioId, string categoria, string concepto)
	{
		Categoria guardada = await _scope.Categorias.RegistrarAsync(new Categoria(usuarioId, categoria));
		return (guardada, await _scope.Conceptos.RegistrarAsync(usuarioId, new Concepto(guardada.Id, concepto)));
	}

	[Fact]
	public async Task Transferir_WhenBothAccountsAreOwn_ShouldStoreTwoLinkedNotesAndMoveBothBalances()
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable billetera) = (await CuentaConSaldoAsync(100m), await CuentaConSaldoAsync(5m, tipo: TipoCuenta.Billetera));

		// Act
		await _scope.Notas.TransferirAsync(_usuario, ahorros.Id, billetera.Id, 30m, Hoy, "Retiro");

		// Assert
		using var scope = new Scope(_database);
		NotaContable debito = Assert.Single(await scope.Notas.ListarAsync(_usuario, ahorros.Id));
		NotaContable credito = Assert.Single(await scope.Notas.ListarAsync(_usuario, billetera.Id));
		Assert.Equal((TipoNota.Debito, 30m, Hoy, "Retiro"), (debito.Tipo, debito.Valor, debito.Fecha, debito.Comentario));
		Assert.Equal((TipoNota.Credito, 30m, Hoy, "Retiro"), (credito.Tipo, credito.Valor, credito.Fecha, credito.Comentario));
		Assert.NotNull(debito.TransferenciaId);
		Assert.Equal(debito.TransferenciaId, credito.TransferenciaId);
		Assert.Equal((billetera.Id, ahorros.Id), (debito.CuentaContraparteId, credito.CuentaContraparteId));
		Assert.Equal((70m, 35m), (await SaldoGuardadoAsync(ahorros.Id), await SaldoGuardadoAsync(billetera.Id)));
	}

	[Theory]
	[InlineData(TipoCuenta.Credito)]
	[InlineData(TipoCuenta.Deuda)]
	public async Task Transferir_WhenDestinationIsLiability_ShouldReduceTheDebt(TipoCuenta tipo)
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable pasivo) = (await CuentaConSaldoAsync(100m), await CuentaConSaldoAsync(-80m, tipo: tipo));

		// Act
		await _scope.Notas.TransferirAsync(_usuario, ahorros.Id, pasivo.Id, 60m, Hoy, null);

		// Assert
		Assert.Equal((40m, -20m), (await SaldoGuardadoAsync(ahorros.Id), await SaldoGuardadoAsync(pasivo.Id)));
	}

	[Fact]
	public async Task Transferir_WhenItIsNotAllowed_ShouldStoreNothing()
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable tarjeta) = (await CuentaConSaldoAsync(100m), await CuentaConSaldoAsync(-500m, tipo: TipoCuenta.Credito));
		CuentaContable ajena = await CuentaConSaldoAsync(100m, _otroUsuario);
		CuentaContable dolares = await _scope.Cuentas.RegistrarAsync(_usuario, new CuentaContable(
			"Dólares", TipoCuenta.Debito, ahorros.PersonaId, 0m, Moneda.USD, EntidadId, Hoy, null));
		Task Transferir(Guid origen, Guid destino, decimal valor) => _scope.Notas.TransferirAsync(_usuario, origen, destino, valor, Hoy, null);

		// Act & Assert: overdraft of an asset, same account, other currency, invalid value, accounts of another user.
		await Assert.ThrowsAsync<ValidationSetException>(() => Transferir(ahorros.Id, tarjeta.Id, 100.01m));
		await Assert.ThrowsAsync<ValidationSetException>(() => Transferir(ahorros.Id, ahorros.Id, 1m));
		await Assert.ThrowsAsync<ValidationSetException>(() => Transferir(ahorros.Id, dolares.Id, 1m));
		await Assert.ThrowsAsync<ValidationSetException>(() => Transferir(ahorros.Id, tarjeta.Id, 0m));
		await Assert.ThrowsAsync<NotFoundException>(() => Transferir(ahorros.Id, ajena.Id, 1m));
		await Assert.ThrowsAsync<NotFoundException>(() => Transferir(ajena.Id, ahorros.Id, 1m));
		Assert.Empty(await _scope.Notas.ListarAsync(_usuario));
		Assert.Equal((100m, -500m), (await SaldoGuardadoAsync(ahorros.Id), await SaldoGuardadoAsync(tarjeta.Id)));
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task ActualizarNota_WhenItIsPartOfATransfer_ShouldCorrectBothSides(bool desdeElOrigen)
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable tarjeta) = (await CuentaConSaldoAsync(100m), await CuentaConSaldoAsync(-80m, tipo: TipoCuenta.Credito));
		(Categoria categoria, _) = await ClasificacionAsync(_usuario, "Tarjeta", "Pago");
		var (origen, destino) = await _scope.Notas.TransferirAsync(_usuario, ahorros.Id, tarjeta.Id, 30m, Hoy, null);
		(NotaContable nota, NotaContable otra) = desdeElOrigen ? (origen, destino) : (destino, origen);

		// Act
		await _scope.Notas.ActualizarAsync(_usuario, nota.Id, 50m, nota.Tipo, Hoy.AddDays(-2), "Cuota", categoria.Id, null);

		// Assert: value, date and comment are shared; the category is of each note.
		using var scope = new Scope(_database);
		NotaContable otraGuardada = await scope.Notas.ObtenerPorIdAsync(_usuario, otra.Id);
		Assert.Equal((50m, otra.Tipo, Hoy.AddDays(-2), "Cuota"), (otraGuardada.Valor, otraGuardada.Tipo, otraGuardada.Fecha, otraGuardada.Comentario));
		Assert.Null(otraGuardada.CategoriaId);
		Assert.Equal(categoria.Id, (await scope.Notas.ObtenerPorIdAsync(_usuario, nota.Id)).CategoriaId);
		Assert.Equal((50m, -30m), (await SaldoGuardadoAsync(ahorros.Id), await SaldoGuardadoAsync(tarjeta.Id)));
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task EliminarNota_WhenItIsPartOfATransfer_ShouldDeleteBothSides(bool desdeElOrigen)
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable tarjeta) = (await CuentaConSaldoAsync(100m), await CuentaConSaldoAsync(-80m, tipo: TipoCuenta.Credito));
		var (origen, destino) = await _scope.Notas.TransferirAsync(_usuario, ahorros.Id, tarjeta.Id, 30m, Hoy, null);

		// Act
		await _scope.Notas.EliminarAsync(_usuario, (desdeElOrigen ? origen : destino).Id);

		// Assert
		using var scope = new Scope(_database);
		Assert.Empty(await scope.Notas.ListarAsync(_usuario));
		Assert.Equal((100m, -80m), (await SaldoGuardadoAsync(ahorros.Id), await SaldoGuardadoAsync(tarjeta.Id)));
	}

	[Fact]
	public async Task EliminarNota_WhenTheDestinationAlreadySpentTheMoney_ShouldRejectItAndKeepBothSides()
	{
		// Arrange: the wallet receives 30 and spends 20.
		(CuentaContable ahorros, CuentaContable billetera) = (await CuentaConSaldoAsync(100m), await CuentaConSaldoAsync(0m, tipo: TipoCuenta.Billetera));
		var (origen, _) = await _scope.Notas.TransferirAsync(_usuario, ahorros.Id, billetera.Id, 30m, Hoy, null);
		await _scope.Notas.RegistrarAsync(_usuario, Nota(20m, TipoNota.Debito, billetera.Id));

		// Act & Assert
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notas.EliminarAsync(_usuario, origen.Id));
		using (var scope = new Scope(_database))
			await Assert.ThrowsAsync<ValidationSetException>(() => scope.Notas.ActualizarAsync(_usuario, origen.Id, 10m, TipoNota.Debito, Hoy, null, null, null));
		Assert.Equal((70m, 10m), (await SaldoGuardadoAsync(ahorros.Id), await SaldoGuardadoAsync(billetera.Id)));
	}

	private static readonly TasaIngresada DosPorCientoMensual = new(2m, TipoTasa.MensualVencida);

	private async Task<CuentaContable> TarjetaAsync(decimal saldo = 0m, int diaCorte = 15, int diaLimitePago = 5)
	{
		CuentaContable cuenta = await CuentaConSaldoAsync(saldo, tipo: TipoCuenta.Credito);
		await _scope.Tarjetas.GuardarAsync(_usuario, cuenta.Id, diaCorte, diaLimitePago, 1000m, DosPorCientoMensual, DosPorCientoMensual);
		return cuenta;
	}

	[Fact]
	public async Task GuardarTarjeta_WhenRepeated_ShouldReplaceTheDataAndReportTheAvailableLimit()
	{
		// Arrange
		CuentaContable cuenta = await TarjetaAsync(-300m);

		// Act
		using (var scope = new Scope(_database))
			await scope.Tarjetas.GuardarAsync(_usuario, cuenta.Id, 20, 10, 2000m, new TasaIngresada(30m, TipoTasa.EfectivaAnual), DosPorCientoMensual);

		// Assert
		using var lectura = new Scope(_database);
		var (guardada, tarjeta) = await lectura.Tarjetas.ObtenerAsync(_usuario, cuenta.Id);
		Assert.NotNull(tarjeta);
		Assert.Equal((20, 10, 2000m, 30m, 2m), (tarjeta.DiaCorte, tarjeta.DiaLimitePago, tarjeta.Cupo, tarjeta.TasaCompras.EfectivaAnual, tarjeta.TasaAvances.MensualVencida));
		Assert.Equal(1700m, tarjeta.CupoDisponible(guardada));
	}

	[Fact]
	public async Task GuardarTarjeta_WhenAccountIsNotACardOrBelongsToAnotherUser_ShouldReject()
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable tarjeta) = (await CuentaConSaldoAsync(100m), await TarjetaAsync());
		Task Guardar(Guid usuario, Guid cuenta) => _scope.Tarjetas.GuardarAsync(usuario, cuenta, 15, 5, 1000m, DosPorCientoMensual, DosPorCientoMensual);

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => Guardar(_usuario, ahorros.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => Guardar(_otroUsuario, tarjeta.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Tarjetas.ObtenerAsync(_otroUsuario, tarjeta.Id));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Tarjetas.EliminarAsync(_otroUsuario, tarjeta.Id));
		Assert.Null((await _scope.Tarjetas.ObtenerAsync(_usuario, ahorros.Id)).Tarjeta);
	}

	[Fact]
	public async Task ActualizarCuenta_WhenItHasCardData_ShouldRejectAnotherTypeUntilItIsRemoved()
	{
		// Arrange
		CuentaContable cuenta = await TarjetaAsync();
		async Task CambiarTipo()
		{
			using var scope = new Scope(_database);
			await scope.Cuentas.ActualizarAsync(_usuario, cuenta.Id, cuenta.Nombre, TipoCuenta.Deuda, cuenta.Moneda, cuenta.IdEntidadFinanciera, cuenta.FechaCorte, null);
		}

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(CambiarTipo);
		await _scope.Tarjetas.EliminarAsync(_usuario, cuenta.Id);
		await CambiarTipo();
	}

	[Fact]
	public async Task EliminarCuenta_WhenItHasCardData_ShouldDeleteBoth()
	{
		// Arrange
		CuentaContable cuenta = await TarjetaAsync();

		// Act
		await _scope.Cuentas.EliminarAsync(_usuario, cuenta.Id);

		// Assert
		using var scope = new Scope(_database);
		await Assert.ThrowsAsync<NotFoundException>(() => scope.Tarjetas.ObtenerAsync(_usuario, cuenta.Id));
	}

	private static PlanIngresado Plan(int cuotas = 3, decimal? tasa = null, bool avance = false) => new(cuotas, tasa, avance, null);

	[Fact]
	public async Task RegistrarCompra_WhenRateIsMissing_ShouldTakeTheOneOfTheCardAndChargeTheWholeValue()
	{
		// Arrange
		CuentaContable cuenta = await CuentaConSaldoAsync(0m, tipo: TipoCuenta.Credito);
		await _scope.Tarjetas.GuardarAsync(_usuario, cuenta.Id, 15, 5, 1000m, DosPorCientoMensual, new TasaIngresada(2.5m, TipoTasa.MensualVencida));

		// Act
		CompraTarjeta compra = await _scope.Compras.RegistrarAsync(_usuario, cuenta.Id, 300m, Hoy, "Nevera", Plan(), null, null);
		CompraTarjeta avance = await _scope.Compras.RegistrarAsync(_usuario, cuenta.Id, 100m, Hoy.AddDays(1), "Cajero", Plan(1, avance: true), null, null);
		await _scope.Compras.RegistrarAsync(_usuario, cuenta.Id, 50m, Hoy.AddDays(2), "Promo", Plan(tasa: 0m), null, null);

		// Assert
		Assert.Equal((2m, 2.5m), (compra.Nota.PlanDeCuotas!.TasaMensual, avance.Nota.PlanDeCuotas!.TasaMensual));
		Assert.Equal(-450m, await SaldoGuardadoAsync(cuenta.Id));
		using var lectura = new Scope(_database);
		Assert.Equal(new[] { 50m, 100m, 300m }, (await lectura.Compras.ListarAsync(_usuario, cuenta.Id)).Select(c => c.Nota.Valor));
	}

	[Fact]
	public async Task ActualizarCompra_WhenDebitHadNoPlan_ShouldDeferItAndMoveTheBalance()
	{
		// Arrange
		CuentaContable cuenta = await TarjetaAsync();
		NotaContable debito = await _scope.Notas.RegistrarAsync(_usuario, Nota(100m, TipoNota.Debito, cuenta.Id));
		NotaContable abono = await _scope.Notas.RegistrarAsync(_usuario, Nota(10m, TipoNota.Credito, cuenta.Id));

		// Act
		using (var scope = new Scope(_database))
			await scope.Compras.ActualizarAsync(_usuario, debito.Id, 120m, Hoy, "Diferida", Plan(6), null, null);

		// Assert
		using var lectura = new Scope(_database);
		CompraTarjeta compra = Assert.Single(await lectura.Compras.ListarAsync(_usuario, cuenta.Id));
		Assert.Equal((debito.Id, 120m, 6), (compra.Nota.Id, compra.Nota.Valor, compra.Cuotas.Count));
		Assert.Equal(-110m, await SaldoGuardadoAsync(cuenta.Id));
		await Assert.ThrowsAsync<ConflictException>(() => lectura.Compras.ActualizarAsync(_usuario, abono.Id, 10m, Hoy, "x", Plan(), null, null));
		await Assert.ThrowsAsync<NotFoundException>(() => lectura.Compras.ActualizarAsync(_otroUsuario, debito.Id, 10m, Hoy, "x", Plan(), null, null));
	}

	[Fact]
	public async Task Compras_WhenAccountIsNotACardWithData_ShouldReject()
	{
		// Arrange
		CuentaContable ahorros = await CuentaConSaldoAsync(500m);
		CuentaContable sinDatos = await CuentaConSaldoAsync(0m, tipo: TipoCuenta.Credito);
		CuentaContable tarjeta = await TarjetaAsync();

		// Act & Assert
		foreach (Guid id in new[] { ahorros.Id, sinDatos.Id })
		{
			await Assert.ThrowsAsync<ConflictException>(() => _scope.Compras.ListarAsync(_usuario, id));
			await Assert.ThrowsAsync<ConflictException>(() => _scope.Compras.RegistrarAsync(_usuario, id, 10m, Hoy, "x", Plan(), null, null));
		}
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Compras.ListarAsync(_otroUsuario, tarjeta.Id));
		Assert.Equal(500m, await SaldoGuardadoAsync(ahorros.Id));
	}

	private static readonly DateOnly Corte = new(2026, 12, 15);
	private static readonly DateOnly TrasElCorte = new(2026, 12, 17);

	[Fact]
	public async Task Extracto_WhenPaidWithATransfer_ShouldBePaidAndTheBalanceShouldOweOnlyLaterInstalments()
	{
		// Arrange: 1200 in 3 instalments, 10 days before it closes: 400 + 8.
		(CuentaContable ahorros, CuentaContable tarjeta) = (await CuentaConSaldoAsync(5000m), await TarjetaAsync());
		await _scope.Compras.RegistrarAsync(_usuario, tarjeta.Id, 1200m, Corte.AddDays(-10), "Nevera", Plan(), null, null);

		// Act
		using (var scope = new Scope(_database))
		{
			await scope.Extractos.RegistrarInteresesAsync(_usuario, tarjeta.Id, null, TrasElCorte);
			ExtractoTarjeta pendiente = await scope.Extractos.ObtenerAsync(_usuario, tarjeta.Id, null, TrasElCorte);
			await scope.Notas.TransferirAsync(_usuario, ahorros.Id, tarjeta.Id, pendiente.Pendiente, TrasElCorte, null);
		}

		// Assert
		using var lectura = new Scope(_database);
		ExtractoTarjeta extracto = await lectura.Extractos.ObtenerAsync(_usuario, tarjeta.Id, null, TrasElCorte);
		Assert.Equal((Corte, 408m, 408m, EstadoExtracto.Pagado), (extracto.Corte, extracto.Total, extracto.Pagado, extracto.Estado(TrasElCorte)));
		Assert.Equal((-800m, 4592m), (await SaldoGuardadoAsync(tarjeta.Id), await SaldoGuardadoAsync(ahorros.Id)));
	}

	[Fact]
	public async Task RegistrarIntereses_WhenRepeated_ShouldKeepOneNoteWithTheCurrentInterest()
	{
		// Arrange
		CuentaContable tarjeta = await TarjetaAsync();
		CompraTarjeta compra = await _scope.Compras.RegistrarAsync(_usuario, tarjeta.Id, 1200m, Corte.AddDays(-10), "Nevera", Plan(), null, null);
		async Task<(decimal Registrados, decimal Saldo, int Notas)> RegistrarAsync()
		{
			using var scope = new Scope(_database);
			ExtractoTarjeta extracto = await scope.Extractos.RegistrarInteresesAsync(_usuario, tarjeta.Id, Corte, TrasElCorte);
			return (extracto.InteresesRegistrados, await SaldoGuardadoAsync(tarjeta.Id), (await scope.Notas.ListarAsync(_usuario, tarjeta.Id)).Length);
		}
		async Task CorregirAsync(decimal valor, int cuotas)
		{
			using var scope = new Scope(_database);
			await scope.Compras.ActualizarAsync(_usuario, compra.Nota.Id, valor, Corte.AddDays(-10), "Nevera", Plan(cuotas), null, null);
		}

		// Act & Assert: charged once, then corrected, then removed when there is no interest.
		Assert.Equal((8m, -1208m, 2), await RegistrarAsync());
		Assert.Equal((8m, -1208m, 2), await RegistrarAsync());
		await CorregirAsync(2400m, 3);
		Assert.Equal((16m, -2416m, 2), await RegistrarAsync());
		await CorregirAsync(2400m, 1);
		Assert.Equal((0m, -2400m, 1), await RegistrarAsync());
	}

	[Fact]
	public async Task Extracto_WhenStatementIsOpenOrCardIsOfAnotherUser_ShouldReject()
	{
		// Arrange
		(CuentaContable ahorros, CuentaContable tarjeta) = (await CuentaConSaldoAsync(10m), await TarjetaAsync());

		// Act & Assert
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Extractos.RegistrarInteresesAsync(_usuario, tarjeta.Id, Corte, hoy: Corte));
		await Assert.ThrowsAsync<ConflictException>(() => _scope.Extractos.ObtenerAsync(_usuario, ahorros.Id, null, TrasElCorte));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Extractos.ObtenerAsync(_otroUsuario, tarjeta.Id, null, TrasElCorte));
		await Assert.ThrowsAsync<NotFoundException>(() => _scope.Extractos.RegistrarInteresesAsync(_otroUsuario, tarjeta.Id, null, TrasElCorte));
	}
}
