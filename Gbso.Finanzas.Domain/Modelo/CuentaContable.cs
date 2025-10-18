using Clean.Sdk.Domain.Model;
using Clean.Sdk.Domain.Validations;
using Gbso.Finanzas.Domain.Modelo;
using Gbso.Finanzas.Domain.Validadores;

namespace Gbso.Finanzas.Domain.Model
{
	public class CuentaContable : IDomainModel
	{
		public int Id { get; private set; }
		public string Nombre { get; private set; }
		public TipoCuenta Tipo { get; private set; }
		public int PersonaId { get; private set; }
		public List<NotaContable> NotasContables { get; private set; }
		public decimal Saldo { get; private set; }
		public Moneda Moneda { get; private set; }
		public Guid IdEntdadFinanciera { get; private set; }
		public DateTime FechaCorte { get; private set; }
		public string Observacion { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// constructor para creación de una nueva cuenta
		/// </summary>
		/// <param name="nombre"></param>
		/// <param name="tipo"></param>
		/// <param name="personaId"></param>
		/// <param name="saldo"></param>
		/// <param name="moneda"></param>
		/// <param name="idEntidadFinanciera"></param>
		/// <param name="fechaCorte"></param>
		/// <param name="observacion"></param>
		public CuentaContable(string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
			: this(default, nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion, CuentaValidaciones.ValidarNuevoRegistro)
		{
		}

		/// <summary>
		/// Constructor para reconstrucción de una cuenta existente
		/// </summary>
		/// <param name="Id"></param>
		/// <param name="nombre"></param>
		/// <param name="tipo"></param>
		/// <param name="personaId"></param>
		/// <param name="saldo"></param>
		/// <param name="moneda"></param>
		/// <param name="idEntidadFinanciera"></param>
		/// <param name="fechaCorte"></param>
		/// <param name="observacion"></param>
		public CuentaContable(int Id, string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
			: this(Id, nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion, CuentaValidaciones.ValidarActualizacion)
		{

		}

		/// <summary>
		/// Constructor privado que implementa la lógica de inicialización y validación
		/// </summary>
		/// <param name="Id"></param>
		/// <param name="nombre"></param>
		/// <param name="tipo"></param>
		/// <param name="personaId"></param>
		/// <param name="saldo"></param>
		/// <param name="moneda"></param>
		/// <param name="idEntidadFinanciera"></param>
		/// <param name="fechaCorte"></param>
		/// <param name="observacion"></param>
		/// <param name="validar"></param>
		private CuentaContable(int Id, string nombre, TipoCuenta tipo, int personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion, Func<CuentaContable, ValidationSet> validar)
		{
			this.Id = Id;
			Nombre = nombre.Trim();
			Tipo = tipo;
			PersonaId = personaId;
			NotasContables = new List<NotaContable>();
			Saldo = saldo;
			Moneda = moneda;
			IdEntdadFinanciera = idEntidadFinanciera;
			FechaCorte = fechaCorte;
			Observacion = observacion.Trim();
			validar.Invoke(this).ValidateAndThrow();
		}
	}
}
