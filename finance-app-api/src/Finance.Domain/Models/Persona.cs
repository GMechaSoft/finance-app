using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Titular de cuentas. Pertenece a un <see cref="Usuario"/>, que la administra junto con sus cuentas
	/// y notas; un usuario puede tener varias personas (por ejemplo, su familia).
	/// </summary>
	public class Persona : IDomainModel
	{
		/// <summary>Longitud máxima de cada nombre y apellido.</summary>
		public const int NombreLongitudMaxima = 50;

		/// <summary>Identificador. Vacío hasta que la persistencia lo asigna.</summary>
		public Guid Id { get; private set; }
		/// <summary>Usuario dueño de la persona. No cambia.</summary>
		public Guid UsuarioId { get; private set; }
		/// <summary>Primer nombre.</summary>
		public string Nombre { get; private set; }
		/// <summary>Segundo nombre; <see langword="null"/> si no tiene.</summary>
		public string? SegundoNombre { get; private set; }
		/// <summary>Primer apellido.</summary>
		public string PrimerApellido { get; private set; }
		/// <summary>Segundo apellido; <see langword="null"/> si no tiene.</summary>
		public string? SegundoApellido { get; private set; }
		/// <summary>Cuentas de la persona.</summary>
		public List<CuentaContable> Cuentas { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea una persona nueva. Valida todos los datos como creación: un dato obligatorio ausente
		/// (<see langword="null"/> o en blanco) es un error de validación.
		/// </summary>
		public Persona(Guid usuarioId, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			nombre = nombre.TrimToNull();
			segundoNombre = segundoNombre.TrimToNull();
			primerApellido = primerApellido.TrimToNull();
			segundoApellido = segundoApellido.TrimToNull();

			ValidarCreacion(usuarioId, nombre, segundoNombre, primerApellido, segundoApellido).ValidateAndThrow();

			UsuarioId = usuarioId;
			Nombre = Validated.Required(nombre);
			SegundoNombre = segundoNombre;
			PrimerApellido = Validated.Required(primerApellido);
			SegundoApellido = segundoApellido;
			Cuentas = new List<CuentaContable>();
		}

		/// <summary>
		/// Rehidrata una persona ya guardada. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
		/// </summary>
		public Persona(Guid id, Guid usuarioId, string nombre, string? segundoNombre, string primerApellido, string? segundoApellido)
		{
			Id = id;
			UsuarioId = usuarioId;
			Nombre = nombre;
			SegundoNombre = segundoNombre;
			PrimerApellido = primerApellido;
			SegundoApellido = segundoApellido;
			Cuentas = new List<CuentaContable>();
		}

		/// <summary>
		/// Actualiza los nombres y apellidos. Valida como actualización y solo los datos que cambian.
		/// Si algo no es válido no cambia nada.
		/// </summary>
		public void Actualizar(string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			nombre = nombre.TrimToNull();
			segundoNombre = segundoNombre.TrimToNull();
			primerApellido = primerApellido.TrimToNull();
			segundoApellido = segundoApellido.TrimToNull();

			ValidarActualizacion(this, nombre, segundoNombre, primerApellido, segundoApellido).ValidateAndThrow();

			Nombre = Validated.Required(nombre);
			SegundoNombre = segundoNombre;
			PrimerApellido = Validated.Required(primerApellido);
			SegundoApellido = segundoApellido;
		}

		private static ValidationSet ValidarCreacion(Guid usuarioId, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear)
				.AddValidation(usuarioId != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(UsuarioId));
			ValidarObligatorio(set, nombre, nameof(Nombre));
			ValidarOpcional(set, segundoNombre, nameof(SegundoNombre));
			ValidarObligatorio(set, primerApellido, nameof(PrimerApellido));
			ValidarOpcional(set, segundoApellido, nameof(SegundoApellido));
			return set;
		}

		private static ValidationSet ValidarActualizacion(Persona actual, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Nombre, nombre, set => ValidarObligatorio(set, nombre, nameof(Nombre)))
				.IfChanged(actual.SegundoNombre, segundoNombre, set => ValidarOpcional(set, segundoNombre, nameof(SegundoNombre)))
				.IfChanged(actual.PrimerApellido, primerApellido, set => ValidarObligatorio(set, primerApellido, nameof(PrimerApellido)))
				.IfChanged(actual.SegundoApellido, segundoApellido, set => ValidarOpcional(set, segundoApellido, nameof(SegundoApellido)));
		}

		private static ValidationSet ValidarObligatorio(ValidationSet set, string? valor, string campo)
			=> set.AddRequiredValidation(valor, MensajesDeValidacion.DatoRequerido, campo, (s, v) => ValidarLongitud(s, v, campo));

		private static ValidationSet ValidarOpcional(ValidationSet set, string? valor, string campo)
			=> set.IfPresent(valor, (s, v) => ValidarLongitud(s, v, campo));

		private static ValidationSet ValidarLongitud(ValidationSet set, string valor, string campo)
			=> set.AddValidation(valor.Length <= NombreLongitudMaxima, MensajesDeValidacion.LongitudMaxima, campo, NombreLongitudMaxima);
	}
}
