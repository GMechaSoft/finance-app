using Clean.Sdk.Domain.Entity;

namespace Gbso.Finanzas.Domain
{
	public class Usuario : DomainEntity<int>
	{
		public string Nombre { get; private set; }
		public string NombreUsuario { get; private set; }
		public string Contrasenia { get; private set; }
		public bool EsActivo { get; private set; }

		public Usuario(string nombre, string nombreUsuario, string contrasenia, bool esActivo)
		{
			Nombre = nombre;
			NombreUsuario = nombreUsuario;
			Contrasenia = contrasenia;
			EsActivo = esActivo;
		}

		public void ActualizarEstado(bool esActivo)
		{
			EsActivo = esActivo;
		}
	}
}