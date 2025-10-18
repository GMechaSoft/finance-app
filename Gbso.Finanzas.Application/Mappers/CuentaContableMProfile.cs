using AutoMapper;
using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Application.Mapper
{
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
					cuenta.IdEntdadFinanciera,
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
