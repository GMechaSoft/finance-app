using MediatR;

namespace Finance.Application.Features.CuentasContables
{
	public record RegistrarCuentaContableCommand : CuentaContableDto, IRequest<CuentaContableDto>
	{
	}
}