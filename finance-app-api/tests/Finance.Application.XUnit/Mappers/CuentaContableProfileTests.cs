using AutoMapper;
using Finance.Application.Features.CuentasContables;
using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Mappers;

public class CuentaContableProfileTests
{
	private readonly IMapper _mapper;

	public CuentaContableProfileTests()
	{
		var configuration = new MapperConfiguration(cfg => cfg.AddProfile<CuentaContableMapProfile>(), NullLoggerFactory.Instance);
		_mapper = configuration.CreateMapper();
	}

	[Fact]
	public void Map_WhenCommandIsValid_ShouldCreateCuentaWithoutId()
	{
		// Arrange
		var command = new RegistrarCuentaContableCommand
		{
			Id = Guid.NewGuid(),
			Nombre = " Cuenta principal ",
			Tipo = TipoCuenta.Debito,
			PersonaId = Guid.NewGuid(),
			Saldo = 1_500_000m,
			Moneda = Moneda.COP,
			IdEntidadFinanciera = Guid.NewGuid(),
			FechaCorte = DateOnly.FromDateTime(DateTime.UtcNow),
			Observacion = " Observación inicial "
		};

		// Act
		var cuenta = _mapper.Map<RegistrarCuentaContableCommand, CuentaContable>(command);

		// Assert
		Assert.Equal(Guid.Empty, cuenta.Id);
		Assert.Equal(command.PersonaId, cuenta.PersonaId);
		Assert.Equal(command.Tipo, cuenta.Tipo);
		Assert.Equal(command.Saldo, cuenta.Saldo);
		Assert.Equal(command.Moneda, cuenta.Moneda);
		Assert.Equal(command.IdEntidadFinanciera, cuenta.IdEntidadFinanciera);
		Assert.Equal(command.FechaCorte, cuenta.FechaCorte);
		Assert.Equal("Cuenta principal", cuenta.Nombre);
		Assert.Equal("Observación inicial", cuenta.Observacion);
	}

	[Fact]
	public void Map_WhenCommandIsInvalid_ShouldThrowValidationSetException()
	{
		// Arrange
		var command = new RegistrarCuentaContableCommand { Nombre = "", PersonaId = Guid.Empty };

		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() => _mapper.Map<RegistrarCuentaContableCommand, CuentaContable>(command));
		Assert.NotEmpty(exception.Errors);
	}

	[Fact]
	public void Map_WhenCuentaIsRehydrated_ShouldPreserveInformation()
	{
		// Arrange
		var cuenta = new CuentaContable(
			Guid.NewGuid(),
			"Caja menor",
			TipoCuenta.Credito,
			personaId: Guid.NewGuid(),
			saldo: 250_000m,
			saldoInicial: 300_000m,
			moneda: Moneda.USD,
			idEntidadFinanciera: Guid.NewGuid(),
			fechaCorte: new DateOnly(2025, 10, 18),
			observacion: "Disponible");

		// Act
		var dto = _mapper.Map<CuentaContableDto>(cuenta);

		// Assert
		Assert.Equal(cuenta.Id, dto.Id);
		Assert.Equal(cuenta.Nombre, dto.Nombre);
		Assert.Equal(cuenta.Tipo, dto.Tipo);
		Assert.Equal(cuenta.PersonaId, dto.PersonaId);
		Assert.Equal(cuenta.Saldo, dto.Saldo);
		Assert.Equal(cuenta.SaldoInicial, dto.SaldoInicial);
		Assert.Equal(cuenta.Moneda, dto.Moneda);
		Assert.Equal(cuenta.IdEntidadFinanciera, dto.IdEntidadFinanciera);
		Assert.Equal(cuenta.FechaCorte, dto.FechaCorte);
		Assert.Equal(cuenta.Observacion, dto.Observacion);
	}
}
