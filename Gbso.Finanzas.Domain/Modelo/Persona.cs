using Clean.Sdk.Domain.Model;
using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Domain.Entity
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
		{
			Nombre = nombre;
			SegundoNombre = segundoNombre;
			PrimerApellido = primerApellido;
			SegundoApellido = sergundoApellido;
			Cuentas = new List<CuentaContable>();
		}
	}
}
