namespace Finance.Application.Features.CuentasContables
{
	public record RegistrarCuentaContableRequest : CuentaContableDto
	{
		protected RegistrarCuentaContableRequest(CuentaContableDto original) : base(original)
		{
		}
	}
}

