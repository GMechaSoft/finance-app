using Clean.Sdk.Domain.Model;
using Clean.Sdk.Domain.Validations;
using Finance.Domain.Validators;
using System.ComponentModel.DataAnnotations;

namespace Finance.Domain.Models
{
	public class Usuario : IDomainModel
	{
		public Guid Id { get; private set; }
		public string Nombre { get; private set; }
		public string NombreUsuario { get; private set; }
		public string Email { get; private set; }
		public string Contrasenia { get; private set; }
		public bool EsActivo { get; private set; }

		object IDomainModel.Id => Id;

		public Usuario(string nombre, string nombreUsuario, string email, string contrasenia, bool esActivo)
			: this(Guid.NewGuid(), nombre, nombreUsuario, email, contrasenia, esActivo, UsuarioValidaciones.ValidarNuevoRegistro)
		{
		}

		public Usuario(Guid id, string nombre, string nombreUsuario, string email, string contrasenia, bool esActivo)
			: this(id, nombre, nombreUsuario, email, contrasenia, esActivo, UsuarioValidaciones.ValidarActualizacion)
		{

		}

		public Usuario(Guid id, string nombre, string nombreUsuario, string email, string contrasenia, bool esActivo, Func<Usuario, ValidationSet> validar)
		{
			Id = id;
			Nombre = nombre;
			NombreUsuario = nombreUsuario;
			Email = email;
			Contrasenia = contrasenia;
			EsActivo = esActivo;
			validar.Invoke(this).ValidateAndThrow();
		}

		public void ActualizarEstado(bool esActivo)
		{
			EsActivo = esActivo;
		}
	}
}