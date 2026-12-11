using MediatR;

namespace Finance.Application.Features.CuentasContables
{
	/// <summary>Creates an account; <see cref="CuentaContableDto.Saldo"/> is its opening balance.</summary>
	public record RegistrarCuentaContableCommand : CuentaContableDto, IRequest<CuentaContableDto>
	{
	}
}
