using Clean.Sdk.Domain.Entity;
using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Domain.Entity
{
	public sealed class Persona : DomainEntity<int>
	{
		public string Nombre { get; private set; }
		public string SegundoNombre { get; private set; }
		public string PrimerApellido { get; private set; }
		public string SergundoApellido { get; private set; }
		public List<Cuenta> Cuentas { get; private set; }

		public Persona(string nombre, string segundoNombre, string primerApellido, string sergundoApellido)
		{
			Nombre = nombre;
			SegundoNombre = segundoNombre;
			PrimerApellido = primerApellido;
			SergundoApellido = sergundoApellido;
			Cuentas = new List<Cuenta>();
		}
	}
}
