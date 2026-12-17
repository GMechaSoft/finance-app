using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Notas
{
	/// <summary>AutoMapper maps from <see cref="NotaContable"/> to <see cref="NotaContableDto"/> and from <see cref="DatosNotaContable"/> to a new <see cref="NotaContable"/>.</summary>
	public class NotaContableMapProfile : Profile
	{
		/// <summary>Registers the note maps.</summary>
		public NotaContableMapProfile()
		{
			CreateMap<NotaContable, NotaContableDto>()
				.ForMember(dto => dto.NumeroCuotas, opt => opt.MapFrom(nota => nota.PlanDeCuotas == null ? null : (int?)nota.PlanDeCuotas.NumeroCuotas));

			// Solo para crear: actualizar carga el modelo y llama a NotaContable.Actualizar.
			// El modelo normaliza y valida; ForAllMembers evita que AutoMapper escriba después en él.
			CreateMap<DatosNotaContable, NotaContable>()
				.ConstructUsing(dto => new NotaContable(dto.Valor, dto.Tipo, dto.Fecha, dto.Comentario, dto.CuentaId, dto.CategoriaId, dto.ConceptoId, null))
				.ForAllMembers(opt => opt.Ignore());
		}
	}
}
