using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Movimiento de débito o crédito sobre una cuenta.
	/// </summary>
	public class NotaContable : IDomainModel
	{
		/// <summary>Longitud máxima del comentario.</summary>
		public const int ComentarioLongitudMaxima = 500;
		/// <summary>Decimal places allowed in the value: the same as the account balance it is added to.</summary>
		public const int ValorDecimalesMaximos = CuentaContable.SaldoDecimalesMaximos;

		/// <summary>Identificador. Vacío hasta que la persistencia lo asigna.</summary>
		public Guid Id { get; private set; }
		/// <summary>Valor del movimiento; el tipo indica si suma o resta.</summary>
		public decimal Valor { get; private set; }
		/// <summary>Débito o crédito.</summary>
		public TipoNota Tipo { get; private set; }
		/// <summary>Comentario opcional.</summary>
		public string? Comentario { get; private set; }
		/// <summary>Fecha en que ocurrió el movimiento.</summary>
		public DateOnly Fecha { get; private set; }
		/// <summary>Cuenta a la que pertenece. No cambia después de crearla.</summary>
		public Guid CuentaId { get; private set; }

		/// <summary>
		/// Effect of the note on the account balance: a credit (deposit) adds and a debit (charge) subtracts.
		/// </summary>
		public decimal ValorConSigno => Tipo == TipoNota.Credito ? Valor : -Valor;

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea una nota nueva. Valida todos los datos como creación: un dato obligatorio ausente
		/// (<see langword="null"/>) es un error de validación.
		/// </summary>
		public NotaContable(decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? cuentaId)
		{
			comentario = comentario.TrimToNull();

			ValidarCreacion(valor, tipo, fecha, comentario, cuentaId).ValidateAndThrow();

			Valor = Validated.Required(valor);
			Tipo = Validated.Required(tipo);
			Fecha = Validated.Required(fecha);
			Comentario = comentario;
			CuentaId = Validated.Required(cuentaId);
		}

		/// <summary>
		/// Rehidrata una nota ya guardada. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
		/// </summary>
		public NotaContable(Guid id, decimal valor, TipoNota tipo, DateOnly fecha, string? comentario, Guid cuentaId)
		{
			Id = id;
			Valor = valor;
			Tipo = tipo;
			Fecha = fecha;
			Comentario = comentario;
			CuentaId = cuentaId;
		}

		/// <summary>
		/// Actualiza los datos editables (todos salvo la cuenta). Valida como actualización
		/// y solo los datos que cambian. Si algo no es válido no cambia nada.
		/// </summary>
		public void Actualizar(decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario)
		{
			comentario = comentario.TrimToNull();

			ValidarActualizacion(this, valor, tipo, fecha, comentario).ValidateAndThrow();

			Valor = Validated.Required(valor);
			Tipo = Validated.Required(tipo);
			Fecha = Validated.Required(fecha);
			Comentario = comentario;
		}

		private static ValidationSet ValidarCreacion(decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? cuentaId)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarValor(set, valor);
			ValidarTipo(set, tipo);
			ValidarFecha(set, fecha);
			ValidarComentario(set, comentario);
			ValidarCuenta(set, cuentaId);
			return set;
		}

		private static ValidationSet ValidarActualizacion(NotaContable actual, decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Valor, valor, set => ValidarValor(set, valor))
				.IfChanged(actual.Tipo, tipo, set => ValidarTipo(set, tipo))
				.IfChanged(actual.Fecha, fecha, set => ValidarFecha(set, fecha))
				.IfChanged(actual.Comentario, comentario, set => ValidarComentario(set, comentario));
		}

		private static ValidationSet ValidarValor(ValidationSet set, decimal? valor)
			=> set.AddRequiredValidation(valor, MensajesDeValidacion.DatoRequerido, nameof(Valor), (s, presente) => s
				.AddValidation(presente > 0, MensajesDeValidacion.MayorQue, nameof(Valor), 0)
				.AddValidation(decimal.Round(presente, ValorDecimalesMaximos) == presente,
					MensajesDeValidacion.DecimalesMaximos, nameof(Valor), ValorDecimalesMaximos));

		private static ValidationSet ValidarTipo(ValidationSet set, TipoNota? tipo)
			=> set.AddRequiredValidation(tipo, MensajesDeValidacion.DatoRequerido, nameof(Tipo),
				(s, presente) => s.AddValidation(Enum.IsDefined(presente), MensajesDeValidacion.ValorNoValido, nameof(Tipo)));

		private static ValidationSet ValidarFecha(ValidationSet set, DateOnly? fecha)
			=> set.AddRequiredValidation(fecha, MensajesDeValidacion.DatoRequerido, nameof(Fecha),
				(s, presente) => s.AddValidation(presente > DateOnly.MinValue, MensajesDeValidacion.ValorNoValido, nameof(Fecha)));

		private static ValidationSet ValidarComentario(ValidationSet set, string? comentario)
			=> set.IfPresent(comentario, (s, presente) => s.AddValidation(presente.Length <= ComentarioLongitudMaxima,
				MensajesDeValidacion.LongitudMaxima, nameof(Comentario), ComentarioLongitudMaxima));

		private static ValidationSet ValidarCuenta(ValidationSet set, Guid? cuentaId)
			=> set.AddRequiredValidation(cuentaId, MensajesDeValidacion.DatoRequerido, nameof(CuentaId),
				(s, presente) => s.AddValidation(presente != Guid.Empty, MensajesDeValidacion.ValorNoValido, nameof(CuentaId)));
	}
}
