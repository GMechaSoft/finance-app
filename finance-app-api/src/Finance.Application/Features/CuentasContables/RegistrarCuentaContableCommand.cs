using MediatR;

namespace Finance.Application.Features.CuentasContables
{
	/// <summary>Creates an account; <see cref="DatosCuentaContable.Saldo"/> is its opening balance.</summary>
	public sealed record RegistrarCuentaContableCommand : DatosCuentaContable, IRequest<CuentaContableDto>;
}
