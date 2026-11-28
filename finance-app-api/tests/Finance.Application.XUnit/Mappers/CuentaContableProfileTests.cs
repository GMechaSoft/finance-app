using AutoMapper;
using Finance.Application.Features.CuentasContables;
using Finance.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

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
	public void Map_Dto_To_Domain_ShouldBuildCuentaContable()
	{
		var dto = new CuentaContableDto
		{
			Id = 0,
			Nombre = " Cuenta principal ",
			Tipo = TipoCuenta.Debito,
			PersonaId = 42,
			Saldo = 1_500_000m,
			Moneda = Moneda.COP,
			IdEntidadFinanciera = Guid.NewGuid(),
			FechaCorte = DateTime.UtcNow,
			Observacion = " Observación inicial "
		};

		var cuenta = _mapper.Map<CuentaContable>(dto);

		Assert.Equal(dto.PersonaId, cuenta.PersonaId);
		Assert.Equal(dto.Tipo, cuenta.Tipo);
		Assert.Equal(dto.Saldo, cuenta.Saldo);
		Assert.Equal(dto.Moneda, cuenta.Moneda);
		Assert.Equal(dto.IdEntidadFinanciera, cuenta.IdEntidadFinanciera);
		Assert.Equal(dto.FechaCorte, cuenta.FechaCorte);
		Assert.Equal(dto.Nombre.Trim(), cuenta.Nombre);
		Assert.Equal(dto.Observacion.Trim(), cuenta.Observacion);
	}

	[Fact]
	public void Map_Domain_To_Dto_ShouldPreserveInformation()
	{
		var cuenta = new CuentaContable(
			15,
			"Caja menor",
			TipoCuenta.Credito,
			personaId: 7,
			saldo: 250_000m,
			moneda: Moneda.USD,
			idEntidadFinanciera: Guid.NewGuid(),
			fechaCorte: new DateTime(2025, 10, 18, 12, 0, 0, DateTimeKind.Utc),
			observacion: "Disponible");

		var dto = _mapper.Map<CuentaContableDto>(cuenta);

		Assert.Equal(cuenta.Id, dto.Id);
		Assert.Equal(cuenta.Nombre, dto.Nombre);
		Assert.Equal(cuenta.Tipo, dto.Tipo);
		Assert.Equal(cuenta.PersonaId, dto.PersonaId);
		Assert.Equal(cuenta.Saldo, dto.Saldo);
		Assert.Equal(cuenta.Moneda, dto.Moneda);
		Assert.Equal(cuenta.IdEntidadFinanciera, dto.IdEntidadFinanciera);
		Assert.Equal(cuenta.FechaCorte, dto.FechaCorte);
		Assert.Equal(cuenta.Observacion, dto.Observacion);
	}
}