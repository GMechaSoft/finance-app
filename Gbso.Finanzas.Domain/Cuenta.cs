using Clean.Sdk.Domain.Entity;

namespace Gbso.Finanzas.Domain.Entity
{
	public class Cuenta : DomainEntity<int>
	{
		public TipoCuenta Tipo { get; private set; }
		public int PersonaId { get; private set; }
		public List<Nota> Notas { get; private set; }

		public Cuenta(int Id, TipoCuenta tipo, int personaId)
		{
			Validar(tipo, personaId);
			this.Id = Id;
			Tipo = tipo;
			PersonaId = personaId;
			Notas = new List<Nota>();
		}

		public Cuenta(TipoCuenta tipo, int personaId)
		{
			Validar(tipo, personaId);
			Tipo = tipo;
			PersonaId = personaId;
			Notas = new List<Nota>();
		}

		private void Validar(TipoCuenta tipo, int personaId)
		{
			if (!Enum.IsDefined(tipo))
			{
				throw new ArgumentException("El tipo de cuenta es incorrecto", nameof(Tipo));
			}
			if (personaId < 0)
			{
				throw new ArgumentException("El identificador de la persona está vacío", nameof(personaId));
			}
		}
	}
}
