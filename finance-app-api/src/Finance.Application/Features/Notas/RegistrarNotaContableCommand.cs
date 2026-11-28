using Finance.Domain.Models;
using MediatR;

namespace Finance.Application.Features.Notas
{
	public record RegistrarNotaContableCommand : NotaContableDto , IRequest<NotaContableDto>
	{
	}
}
