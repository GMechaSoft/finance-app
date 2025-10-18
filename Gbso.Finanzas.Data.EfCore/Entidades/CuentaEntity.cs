using Clean.Sdk.Data.EfCore.Entities;
using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Data.EfCore.Entidades
{
	public sealed class CuentaEntity : Cuenta, IAuditableEntity
	{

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
