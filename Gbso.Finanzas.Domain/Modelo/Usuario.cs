using Clean.Sdk.Domain.Model;

namespace Gbso.Finanzas.Domain.Modelo
{
	public class Usuario : IDomainModel
	{
		public Guid Id { get; private set; }
		public string Nombre { get; private set; }
		public string NombreUsuario { get; private set; }
		public string Contrasenia { get; private set; }
		public bool EsActivo { get; private set; }

		object IDomainModel.Id => Id;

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