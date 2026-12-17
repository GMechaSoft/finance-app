using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	/// <summary>AutoMapper maps from <see cref="CuentaContable"/> to <see cref="CuentaContableDto"/> and from <see cref="DatosCuentaContable"/> to a new <see cref="CuentaContable"/>.</summary>
	public class CuentaContableMapProfile : Profile
	{
		/// <summary>Registers the account maps.</summary>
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

			// Only to create: updating loads the model and calls CuentaContable.Actualizar.
			// The model normalizes and validates; ForAllMembers keeps AutoMapper from writing to it afterwards.
			CreateMap<DatosCuentaContable, CuentaContable>()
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
