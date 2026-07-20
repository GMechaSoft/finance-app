using AutoMapper;
using Clean.Sdk.Application.Mapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	[MapperProfile]
	public class CuentaContableMapProfile : Profile
	{
		public CuentaContableMapProfile()
		{
			CreateMap<CuentaContable, CuentaContableDto>()
				.ConstructUsing(cuenta => new CuentaContableDto(
					cuenta.Id,
					cuenta.Nombre,
					cuenta.Tipo,
					cuenta.PersonaId,
					cuenta.Saldo,
					cuenta.Moneda,
					cuenta.IdEntidadFinanciera,
					cuenta.FechaCorte,
					cuenta.Observacion));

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
