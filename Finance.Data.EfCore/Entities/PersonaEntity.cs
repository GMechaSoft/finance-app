using Clean.Sdk.Data.EfCore.Entities;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.Entities
{
	public sealed class PersonaEntity : Persona, IDomainEntity
	{
		public PersonaEntity(string nombre, string segundoNombre, string primerApellido, string segundoApellido)
			: base(nombre, segundoNombre, primerApellido, segundoApellido)
		{
		}

		public object Id => throw new NotImplementedException();
	}
}
