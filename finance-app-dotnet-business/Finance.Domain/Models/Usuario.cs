using Clean.Sdk.Domain.Model;

namespace Finance.Domain.Models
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
			: this(Guid.NewGuid(), nombre, nombreUsuario, contrasenia, esActivo)
		{
		}

		public Usuario(Guid id, string nombre, string nombreUsuario, string contrasenia, bool esActivo)
		{
			Id = id;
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