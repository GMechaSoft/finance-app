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

		/// <summary>Identificador. Vacío hasta que la persistencia lo asigna.</summary>
		public Guid Id { get; private set; }
		/// <summary>Valor del movimiento; el tipo indica si suma o resta.</summary>
		public float Valor { get; private set; }
		/// <summary>Débito o crédito.</summary>
		public TipoNota Tipo { get; private set; }
		/// <summary>Comentario opcional.</summary>
		public string? Comentario { get; private set; }
		/// <summary>Cuenta a la que pertenece. No cambia después de crearla.</summary>
		public Guid CuentaId { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea una nota nueva. Valida todos los datos como creación.
		/// </summary>
		public NotaContable(float valor, TipoNota tipo, string? comentario, Guid cuentaId)
		{
			comentario = Normalizar(comentario);

			ValidarCreacion(valor, tipo, comentario, cuentaId).ValidateAndThrow();

			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
			CuentaId = cuentaId;
		}

		/// <summary>
		/// Rehidrata una nota ya guardada. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
		/// </summary>
		public NotaContable(Guid id, float valor, TipoNota tipo, string? comentario, Guid cuentaId)
		{
			Id = id;
			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
			CuentaId = cuentaId;
		}

		/// <summary>
		/// Actualiza los datos editables (todos salvo la cuenta). Valida como actualización
		/// y solo los datos que cambian. Si algo no es válido no cambia nada.
		/// </summary>
		public void Actualizar(float valor, TipoNota tipo, string? comentario)
		{
			comentario = Normalizar(comentario);

			ValidarActualizacion(this, valor, tipo, comentario).ValidateAndThrow();

			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
		}

		private static ValidationSet ValidarCreacion(float valor, TipoNota tipo, string? comentario, Guid cuentaId)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarValor(set, valor);
			ValidarTipo(set, tipo);
			ValidarComentario(set, comentario);
			ValidarCuenta(set, cuentaId);
			return set;
		}

		private static ValidationSet ValidarActualizacion(NotaContable actual, float valor, TipoNota tipo, string? comentario)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Valor, valor, set => ValidarValor(set, valor))
				.IfChanged(actual.Tipo, tipo, set => ValidarTipo(set, tipo))
				.IfChanged(actual.Comentario, comentario, set => ValidarComentario(set, comentario));
		}

		private static ValidationSet ValidarValor(ValidationSet set, float valor)
			=> set.AddValidation(valor > 0, MensajesDeValidacion.MayorQue, nameof(Valor), 0);

		private static ValidationSet ValidarTipo(ValidationSet set, TipoNota tipo)
			=> set.AddValidation(Enum.IsDefined(tipo), MensajesDeValidacion.ValorNoValido, nameof(Tipo));

		private static ValidationSet ValidarComentario(ValidationSet set, string? comentario)
			=> set.AddValidation(comentario is null || comentario.Length <= ComentarioLongitudMaxima,
				MensajesDeValidacion.LongitudMaxima, nameof(Comentario), ComentarioLongitudMaxima);

		private static ValidationSet ValidarCuenta(ValidationSet set, Guid cuentaId)
			=> set.AddValidation(cuentaId != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(CuentaId));

		/// <summary>Sin espacios sobrantes; un comentario vacío se guarda como null.</summary>
		private static string? Normalizar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
	}
}
