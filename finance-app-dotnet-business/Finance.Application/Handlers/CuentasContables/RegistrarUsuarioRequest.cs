using Finance.Application.Dtos;

namespace Finance.Application.Handlers.CuentasContables
{
	public record RegistrarUsuarioRequest : CuentaDto
	{
		protected RegistrarUsuarioRequest(CuentaDto original) : base(original)
		{
		}
	}
}

