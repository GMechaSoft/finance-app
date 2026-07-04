using Clean.Sdk.Application.Mapper;
using AutoMapper;
using Finance.Application.Dtos;
using Finance.Domain.Models;

namespace Finance.Application.Mapper
{
	[MapperProfile]
	public class CuentaContableMProfile : Profile
	{
		public CuentaContableMProfile()
		{
			CreateMap<CuentaContable, CuentaDto>()
				.ConstructUsing(cuenta => new CuentaDto(
					cuenta.Id,
					cuenta.Nombre,
					cuenta.Tipo,
					cuenta.PersonaId,
					cuenta.Saldo,
					cuenta.Moneda,
					cuenta.IdEntidadFinanciera,
					cuenta.FechaCorte,
					cuenta.Observacion));

			CreateMap<CuentaDto, CuentaContable>()
				.ConstructUsing(dto => dto.Id > 0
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
