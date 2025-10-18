using Gbso.Finanzas.Application.Dtos;

namespace Gbso.Finanzas.Application.Handlers.CuentasContables
{
	public record RegistrarUsuarioRequest : CuentaDto
	{
		protected RegistrarUsuarioRequest(CuentaDto original) : base(original)
		{
		}
	}
}
