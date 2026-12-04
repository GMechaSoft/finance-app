using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	public class CuentaContableMapProfile : Profile
	{
		public CuentaContableMapProfile()
		{
			CreateMap<CuentaContable, CuentaContableDto>()
				.ConstructUsing(cuenta => new CuentaContableDto
				{
					Id = cuenta.Id,
					Nombre = cuenta.Nombre,
					Tipo = cuenta.Tipo,
					PersonaId = cuenta.PersonaId,
					Saldo = cuenta.Saldo,
					SaldoInicial = cuenta.SaldoInicial,
					Moneda = cuenta.Moneda,
					IdEntidadFinanciera = cuenta.IdEntidadFinanciera,
					FechaCorte = cuenta.FechaCorte,
					Observacion = cuenta.Observacion
				});

			// Solo para crear: actualizar carga el modelo y llama a CuentaContable.Actualizar.
			// El modelo normaliza y valida; ForAllMembers evita que AutoMapper escriba después en él.
			CreateMap<CuentaContableDto, CuentaContable>()
				.ConstructUsing(dto => new CuentaContable(
					dto.Nombre,
					dto.Tipo,
					dto.PersonaId,
					dto.Saldo,
					dto.Moneda,
					dto.IdEntidadFinanciera,
					dto.FechaCorte,
					dto.Observacion))
				.ForAllMembers(opt => opt.Ignore());
		}
	}
}
