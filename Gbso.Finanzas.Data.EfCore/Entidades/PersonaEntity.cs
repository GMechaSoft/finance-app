using Clean.Sdk.Data.EfCore.Entities;
using Gbso.Finanzas.Domain.Entity;

namespace Gbso.Finanzas.Data.EfCore.Entidades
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
