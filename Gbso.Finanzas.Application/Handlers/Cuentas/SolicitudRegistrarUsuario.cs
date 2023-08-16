using Gbso.Finanzas.Application.Dtos;

namespace Gbso.Finanzas.Application.Handlers.Cuentas
{
	public record SolicitudRegistrarUsuario : CuentaDto
	{
		protected SolicitudRegistrarUsuario(CuentaDto original) : base(original)
		{
		}
	}
}
