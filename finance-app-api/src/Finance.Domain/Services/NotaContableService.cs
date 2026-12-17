using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="INotaContableService"/>
	/// <remarks>
	/// The repositories share the same unit of work, so a single <c>SaveChangesAsync</c> stores the note
	/// and the new balance of its account together, and both sides of a transfer.
	/// </remarks>
	[Service]
	public sealed class NotaContableService : Service, INotaContableService
	{
		private readonly INotaContableRepository _notaContableRepository;
		private readonly ICuentaContableRepository _cuentaContableRepository;
		private readonly ICategoriaRepository _categoriaRepository;
		private readonly IConceptoRepository _conceptoRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public NotaContableService(
			INotaContableRepository notaContableRepository,
			ICuentaContableRepository cuentaContableRepository,
			ICategoriaRepository categoriaRepository,
			IConceptoRepository conceptoRepository,
			ILoggerService logger)
			: base(logger)
		{
			_notaContableRepository = notaContableRepository;
			_cuentaContableRepository = cuentaContableRepository;
			_categoriaRepository = categoriaRepository;
			_conceptoRepository = conceptoRepository;
		}

		/// <inheritdoc />
		public async Task<NotaContable> RegistrarAsync(Guid usuarioId, NotaContable nota, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(nota);
			CuentaContable cuenta = await ObtenerCuentaDelUsuarioAsync(usuarioId, nota.CuentaId, cancellationToken);
			await ValidarClasificacionAsync(usuarioId, nota, categoriaAnterior: null, conceptoAnterior: null, cancellationToken);
			cuenta.RegistrarMovimiento(nota);

			NotaContable registrada = await _notaContableRepository.SaveAsync(nota, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _notaContableRepository.SaveChangesAsync(cancellationToken);
			return registrada;
		}

		/// <inheritdoc />
		public async Task<(NotaContable Origen, NotaContable Destino)> TransferirAsync(
			Guid usuarioId, Guid cuentaOrigenId, Guid cuentaDestinoId, decimal? valor, DateOnly? fecha, string? comentario, CancellationToken cancellationToken = default)
		{
			CuentaContable origen = await ObtenerCuentaDelUsuarioAsync(usuarioId, cuentaOrigenId, cancellationToken);
			CuentaContable destino = await ObtenerCuentaDelUsuarioAsync(usuarioId, cuentaDestinoId, cancellationToken);
			new ValidationSet(MensajesDeValidacion.TransferenciaInvalida)
				.AddValidation(origen.Id != destino.Id, MensajesDeValidacion.TransferenciaMismaCuenta)
				.AddValidation(origen.Moneda == destino.Moneda, MensajesDeValidacion.TransferenciaOtraMoneda)
				.ValidateAndThrow();

			var debito = new NotaContable(valor, TipoNota.Debito, fecha, comentario, origen.Id);
			var credito = new NotaContable(valor, TipoNota.Credito, fecha, comentario, destino.Id);
			origen.RegistrarMovimiento(debito);
			destino.RegistrarMovimiento(credito);

			// Persistence assigns the ids, so the debit is added first: its id identifies the transfer.
			debito = await _notaContableRepository.SaveAsync(debito, cancellationToken);
			debito.EnlazarTransferencia(debito.Id, destino.Id);
			credito.EnlazarTransferencia(debito.Id, origen.Id);
			debito = await _notaContableRepository.UpdateAsync(debito, cancellationToken);
			credito = await _notaContableRepository.SaveAsync(credito, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(origen, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(destino, cancellationToken);
			await _notaContableRepository.SaveChangesAsync(cancellationToken);
			return (debito, credito);
		}

		/// <inheritdoc />
		public async Task<NotaContable> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _notaContableRepository.ObtenerDelUsuarioAsync(usuarioId, id, cancellationToken), id);

		/// <inheritdoc />
		public async Task<NotaContable[]> ListarAsync(Guid usuarioId, Guid? cuentaId = null, CancellationToken cancellationToken = default)
		{
			if (cuentaId is not Guid id) return await _notaContableRepository.ListarDelUsuarioAsync(usuarioId, cancellationToken);

			await ObtenerCuentaDelUsuarioAsync(usuarioId, id, cancellationToken);
			return await _notaContableRepository.ObtenerPorCuentaIdAsync(id, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<NotaContable> ActualizarAsync(Guid usuarioId, Guid id, decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? categoriaId, Guid? conceptoId, PlanIngresado? plan = null, CancellationToken cancellationToken = default)
		{
			NotaContable nota = await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			CuentaContable cuenta = await GetRequiredAsync(_cuentaContableRepository, nota.CuentaId, cancellationToken);

			decimal valorConSignoAnterior = nota.ValorConSigno;
			(Guid? categoriaAnterior, Guid? conceptoAnterior) = (nota.CategoriaId, nota.ConceptoId);
			nota.Actualizar(valor, tipo, fecha, comentario, categoriaId, conceptoId, plan);
			await ValidarClasificacionAsync(usuarioId, nota, categoriaAnterior, conceptoAnterior, cancellationToken);
			cuenta.CorregirMovimiento(valorConSignoAnterior, nota);

			if (await ObtenerContraparteAsync(nota, cancellationToken) is (NotaContable otra, CuentaContable otraCuenta))
			{
				decimal otroValorAnterior = otra.ValorConSigno;
				otra.Actualizar(nota.Valor, otra.Tipo, nota.Fecha, nota.Comentario, otra.CategoriaId, otra.ConceptoId);
				otraCuenta.CorregirMovimiento(otroValorAnterior, otra);
				await _notaContableRepository.UpdateAsync(otra, cancellationToken);
				await _cuentaContableRepository.UpdateAsync(otraCuenta, cancellationToken);
			}

			NotaContable actualizada = await _notaContableRepository.UpdateAsync(nota, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _notaContableRepository.SaveChangesAsync(cancellationToken);
			return actualizada;
		}

		/// <inheritdoc />
		public async Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			NotaContable nota = await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			CuentaContable cuenta = await GetRequiredAsync(_cuentaContableRepository, nota.CuentaId, cancellationToken);
			cuenta.AnularMovimiento(nota);

			if (await ObtenerContraparteAsync(nota, cancellationToken) is (NotaContable otra, CuentaContable otraCuenta))
			{
				otraCuenta.AnularMovimiento(otra);
				await _notaContableRepository.DeleteByIdAsync(otra.Id, cancellationToken);
				await _cuentaContableRepository.UpdateAsync(otraCuenta, cancellationToken);
			}

			await _notaContableRepository.DeleteByIdAsync(id, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _notaContableRepository.SaveChangesAsync(cancellationToken);
		}

		/// <summary>The other note of the transfer and its account, or <see langword="null"/> if the note is not part of one.</summary>
		private async Task<(NotaContable Nota, CuentaContable Cuenta)?> ObtenerContraparteAsync(NotaContable nota, CancellationToken cancellationToken)
		{
			if (nota.TransferenciaId is not Guid transferenciaId) return null;

			// Both accounts were of the user when the transfer was made, and an account never changes its owner.
			NotaContable otra = Required(await _notaContableRepository.ObtenerContraparteAsync(transferenciaId, nota.Id, cancellationToken), transferenciaId);
			return (otra, await GetRequiredAsync(_cuentaContableRepository, otra.CuentaId, cancellationToken));
		}

		private async Task<CuentaContable> ObtenerCuentaDelUsuarioAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken)
			=> Required(await _cuentaContableRepository.ObtenerDelUsuarioAsync(usuarioId, cuentaId, cancellationToken), cuentaId);

		/// <summary>
		/// Checks the category and concept that the note did not have before: they belong to the user, are active, and the
		/// concept is one of the category. What the note already had is not checked again, so a note classified with
		/// something deactivated later can still be corrected.
		/// </summary>
		private async Task ValidarClasificacionAsync(Guid usuarioId, NotaContable nota, Guid? categoriaAnterior, Guid? conceptoAnterior, CancellationToken cancellationToken)
		{
			var set = new ValidationSet(MensajesDeValidacion.ClasificacionInvalida);

			if (nota.CategoriaId is Guid categoriaId && categoriaId != categoriaAnterior)
			{
				Categoria categoria = Required(await _categoriaRepository.ObtenerDelUsuarioAsync(usuarioId, categoriaId, cancellationToken), categoriaId);
				set.AddValidation(categoria.EsActiva, MensajesDeValidacion.OpcionInactiva, nameof(Categoria));
			}

			if (nota.ConceptoId is Guid conceptoId && (conceptoId != conceptoAnterior || nota.CategoriaId != categoriaAnterior))
			{
				Concepto concepto = Required(await _conceptoRepository.ObtenerDelUsuarioAsync(usuarioId, conceptoId, cancellationToken), conceptoId);
				set.AddValidation(concepto.CategoriaId == nota.CategoriaId, MensajesDeValidacion.ConceptoDeOtraCategoria, nameof(Concepto))
					.AddValidation(concepto.EsActivo, MensajesDeValidacion.OpcionInactiva, nameof(Concepto));
			}

			set.ValidateAndThrow();
		}
	}
}
