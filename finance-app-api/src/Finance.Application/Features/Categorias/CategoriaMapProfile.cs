using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Categorias;

/// <summary>AutoMapper map from <see cref="Categoria"/> to <see cref="CategoriaDto"/>.</summary>
public class CategoriaMapProfile : Profile
{
	/// <summary>Registers the map.</summary>
	public CategoriaMapProfile()
	{
		CreateMap<Categoria, CategoriaDto>();
	}
}
