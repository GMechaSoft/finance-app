using Clean.Sdk.Domain.Entity;
using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Domain.Entidades
{
	public class CuentaEntity : Cuenta, IAuditableEntity
	{
		object IDomainEntity.Id => Id;
		//public DateTime FechaCreacion { get => SaveDate; }
		//public DateTime? FechaModificacion { get => LastUpdate; }

		public CuentaEntity(string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
			: base(nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion)
		{
			// Constructor para creación
		}

		public CuentaEntity(int id, string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
			: base(id, nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion)
		{
			// Constructor para reconstrucción
		}
	}
}
