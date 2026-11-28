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
					Moneda = cuenta.Moneda,
					IdEntidadFinanciera = cuenta.IdEntidadFinanciera,
					FechaCorte = cuenta.FechaCorte,
					Observacion = cuenta.Observacion
				});

			CreateMap<CuentaContableDto, CuentaContable>()
				.ConstructUsing(dto => dto.Id != default
					? new CuentaContable(
						dto.Id,
						(dto.Nombre ?? string.Empty).Trim(),
						dto.Tipo,
						dto.PersonaId,
						dto.Saldo,
						dto.Moneda,
						dto.IdEntidadFinanciera,
						dto.FechaCorte,
						(dto.Observacion ?? string.Empty).Trim())
					: new CuentaContable(
						(dto.Nombre ?? string.Empty).Trim(),
						dto.Tipo,
						dto.PersonaId,
						dto.Saldo,
						dto.Moneda,
						dto.IdEntidadFinanciera,
						dto.FechaCorte,
						(dto.Observacion ?? string.Empty).Trim()))
				.ForAllMembers(opt => opt.Ignore());
		}
	}
}
