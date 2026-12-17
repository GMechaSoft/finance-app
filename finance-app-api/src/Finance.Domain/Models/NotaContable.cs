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
		/// <summary>Id of its <see cref="Categoria"/>; <see langword="null"/> if it is not classified.</summary>
		public Guid? CategoriaId { get; private set; }
		/// <summary>Id of its <see cref="Concepto"/>, which belongs to the category; <see langword="null"/> if it has none.</summary>
		public Guid? ConceptoId { get; private set; }
		/// <summary>Shared by the two notes of a transfer: the id of the debit one. <see langword="null"/> if it is not part of a transfer.</summary>
		public Guid? TransferenciaId { get; private set; }
		/// <summary>Account of the other note of the transfer; <see langword="null"/> if it is not part of one.</summary>
		public Guid? CuentaContraparteId { get; private set; }
		/// <summary>Instalments of a card purchase; <see langword="null"/> in any other note.</summary>
		public PlanDeCuotas? PlanDeCuotas { get; private set; }
		/// <summary>Statement date of the card whose interest this note charges; <see langword="null"/> in any other note.</summary>
		public DateOnly? InteresesDelCorte { get; private set; }

		/// <summary>
		/// Effect of the note on the account balance: a credit (deposit) adds and a debit (charge) subtracts.
		/// </summary>
		public decimal ValorConSigno => Tipo == TipoNota.Credito ? Valor : -Valor;

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea una nota nueva. Valida todos los datos como creación: un dato obligatorio ausente
		/// (<see langword="null"/>) es un error de validación. Con <paramref name="plan"/> es una compra con tarjeta:
		/// un débito con comentario.
		/// </summary>
		public NotaContable(decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? cuentaId, Guid? categoriaId = null, Guid? conceptoId = null, PlanIngresado? plan = null)
		{
			comentario = comentario.TrimToNull();

			ValidarCompra(ValidarCreacion(valor, tipo, fecha, comentario, cuentaId, categoriaId, conceptoId), plan, plan is not null, tipo, comentario)
				.ValidateAndThrow();

			Valor = Validated.Required(valor);
			Tipo = Validated.Required(tipo);
			Fecha = Validated.Required(fecha);
			Comentario = comentario;
			CuentaId = Validated.Required(cuentaId);
			CategoriaId = categoriaId;
			ConceptoId = conceptoId;
			PlanDeCuotas = plan is null ? null : new PlanDeCuotas(plan);
		}

		/// <summary>
		/// Rehidrata una nota ya guardada. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
		/// </summary>
		public NotaContable(Guid id, decimal valor, TipoNota tipo, DateOnly fecha, string? comentario, Guid cuentaId, Guid? categoriaId, Guid? conceptoId, Guid? transferenciaId, Guid? cuentaContraparteId, PlanDeCuotas? planDeCuotas = null, DateOnly? interesesDelCorte = null)
		{
			Id = id;
			Valor = valor;
			Tipo = tipo;
			Fecha = fecha;
			Comentario = comentario;
			CuentaId = cuentaId;
			CategoriaId = categoriaId;
			ConceptoId = conceptoId;
			TransferenciaId = transferenciaId;
			CuentaContraparteId = cuentaContraparteId;
			PlanDeCuotas = planDeCuotas;
			InteresesDelCorte = interesesDelCorte;
		}

		/// <summary>Creates the debit that charges to a card the interest of a statement, dated on the day it closes.</summary>
		public static NotaContable DeIntereses(Guid cuentaId, DateOnly corte, decimal valor)
			=> new(valor, TipoNota.Debito, corte, string.Format(MensajesDeValidacion.InteresesDelCorte, corte), cuentaId) { InteresesDelCorte = corte };

		/// <summary>
		/// Actualiza los datos editables (todos salvo la cuenta). Valida como actualización
		/// y solo los datos que cambian. Si algo no es válido no cambia nada.
		/// </summary>
		/// <remarks>Without <paramref name="plan"/>, a purchase keeps the instalments it has.</remarks>
		public void Actualizar(decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? categoriaId, Guid? conceptoId, PlanIngresado? plan = null)
		{
			comentario = comentario.TrimToNull();

			ValidarCompra(ValidarActualizacion(this, valor, tipo, fecha, comentario, categoriaId, conceptoId), plan, plan is not null || PlanDeCuotas is not null, tipo, comentario)
				.ValidateAndThrow();

			Valor = Validated.Required(valor);
			Tipo = Validated.Required(tipo);
			Fecha = Validated.Required(fecha);
			Comentario = comentario;
			CategoriaId = categoriaId;
			ConceptoId = conceptoId;
			if (plan is not null) PlanDeCuotas = new PlanDeCuotas(plan);
		}

		/// <summary>
		/// Makes the note one of the two sides of a transfer. From then on its type cannot change, because it is the
		/// direction of the transfer.
		/// </summary>
		/// <exception cref="InvalidOperationException">It is already part of a transfer.</exception>
		public void EnlazarTransferencia(Guid transferenciaId, Guid cuentaContraparteId)
		{
			if (TransferenciaId is not null) throw new InvalidOperationException("The note is already part of a transfer.");
			TransferenciaId = transferenciaId;
			CuentaContraparteId = cuentaContraparteId;
		}

		private static ValidationSet ValidarCreacion(decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? cuentaId, Guid? categoriaId, Guid? conceptoId)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarValor(set, valor);
			ValidarTipo(set, tipo);
			ValidarFecha(set, fecha);
			ValidarComentario(set, comentario);
			ValidarCuenta(set, cuentaId);
			ValidarClasificacion(set, categoriaId, conceptoId);
			return set;
		}

		private static ValidationSet ValidarActualizacion(NotaContable actual, decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? categoriaId, Guid? conceptoId)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Valor, valor, set => ValidarValor(set, valor))
				.IfChanged(actual.Tipo, tipo, set => ValidarTipo(set, tipo)
					.AddValidation(actual.TransferenciaId is null, MensajesDeValidacion.TransferenciaTipoFijo, nameof(Tipo))
					.AddValidation(actual.InteresesDelCorte is null, MensajesDeValidacion.InteresesTipoFijo, nameof(Tipo)))
				.IfChanged(actual.Fecha, fecha, set => ValidarFecha(set, fecha))
				.IfChanged(actual.Comentario, comentario, set => ValidarComentario(set, comentario))
				.IfChanged((actual.CategoriaId, actual.ConceptoId), (categoriaId, conceptoId), set => ValidarClasificacion(set, categoriaId, conceptoId));
		}

		/// <summary>A purchase is a debit with a description. Its plan is only validated when it is a new one.</summary>
		private static ValidationSet ValidarCompra(ValidationSet set, PlanIngresado? plan, bool esCompra, TipoNota? tipo, string? comentario)
		{
			if (!esCompra) return set;
			if (plan is not null) PlanDeCuotas.Validar(set, plan);
			return set
				.AddValidation(tipo is null or TipoNota.Debito, MensajesDeValidacion.CompraTipoFijo, nameof(Tipo))
				.AddValidation(comentario is not null, MensajesDeValidacion.DatoRequerido, nameof(Comentario));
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

		/// <summary>Both are optional, but a concept only makes sense inside its category. The service checks that they exist and match.</summary>
		private static ValidationSet ValidarClasificacion(ValidationSet set, Guid? categoriaId, Guid? conceptoId)
			=> set.AddValidation(conceptoId is null || categoriaId is not null, MensajesDeValidacion.ConceptoSinCategoria, nameof(ConceptoId));
	}
}
