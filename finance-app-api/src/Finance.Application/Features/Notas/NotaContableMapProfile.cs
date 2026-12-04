using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Notas
{
	public class NotaContableMapProfile : Profile
	{
		public NotaContableMapProfile()
		{
			CreateMap<NotaContable, NotaContableDto>();

			// Solo para crear: actualizar carga el modelo y llama a NotaContable.Actualizar.
			// El modelo normaliza y valida; ForAllMembers evita que AutoMapper escriba después en él.
			CreateMap<NotaContableDto, NotaContable>()
				.ConstructUsing(dto => new NotaContable(dto.Valor, dto.Tipo, dto.Fecha, dto.Comentario, dto.CuentaId))
				.ForAllMembers(opt => opt.Ignore());
		}
	}
}
