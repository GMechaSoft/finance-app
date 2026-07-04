using Clean.Sdk.Domain.Model;

namespace Finance.Domain.Models
{
	public class Persona : IDomainModel
	{
		public Guid Id { get; private set; }
		public string Nombre { get; private set; }
		public string SegundoNombre { get; private set; }
		public string PrimerApellido { get; private set; }
		public string SegundoApellido { get; private set; }
		public List<CuentaContable> Cuentas { get; private set; }

		object IDomainModel.Id => Id;

		public Persona(string nombre, string segundoNombre, string primerApellido, string sergundoApellido)
			: this(Guid.NewGuid(), nombre, segundoNombre, primerApellido, sergundoApellido)
		{
		}

		public Persona(Guid id, string nombre, string segundoNombre, string primerApellido, string sergundoApellido)
		{
			Id = id;
			Nombre = nombre;
			SegundoNombre = segundoNombre;
			PrimerApellido = primerApellido;
			SegundoApellido = sergundoApellido;
			Cuentas = new List<CuentaContable>();
		}
	}
}
