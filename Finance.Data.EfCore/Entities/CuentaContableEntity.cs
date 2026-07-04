using Clean.Sdk.Data.EfCore.Entities;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.Entities
{
	public sealed class CuentaContableEntity : CuentaContable, IAuditableEntity
	{
		public CuentaContableEntity(string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
			: base(nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion)
		{
		}

		public CuentaContableEntity(int id, string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
			: base(id, nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion)
		{
		}
	}
}