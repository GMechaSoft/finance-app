using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="INotaContableService"/>
	/// <remarks>
	/// Both repositories share the same unit of work, so a single <c>SaveChangesAsync</c> stores the note
	/// and the new balance of its account together.
	/// </remarks>
	[Service]
	public sealed class NotaContableService : Service, INotaContableService
	{
		private readonly INotaContableRepository _notaContableRepository;
		private readonly ICuentaContableRepository _cuentaContableRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public NotaContableService(INotaContableRepository notaContableRepository, ICuentaContableRepository cuentaContableRepository, ILoggerService logger)
			: base(logger)
		{
			_notaContableRepository = notaContableRepository;
			_cuentaContableRepository = cuentaContableRepository;
		}

		/// <inheritdoc />
		public async Task<NotaContable> RegistrarAsync(Guid usuarioId, NotaContable nota, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(nota);
			CuentaContable cuenta = await ObtenerCuentaDelUsuarioAsync(usuarioId, nota.CuentaId, cancellationToken);
			cuenta.RegistrarMovimiento(nota);

			NotaContable registrada = await _notaContableRepository.SaveAsync(nota, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _notaContableRepository.SaveChangesAsync(cancellationToken);
			return registrada;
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
		public async Task<NotaContable> ActualizarAsync(Guid usuarioId, Guid id, decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, CancellationToken cancellationToken = default)
		{
			NotaContable nota = await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			CuentaContable cuenta = await GetRequiredAsync(_cuentaContableRepository, nota.CuentaId, cancellationToken);

			decimal valorConSignoAnterior = nota.ValorConSigno;
			nota.Actualizar(valor, tipo, fecha, comentario);
			cuenta.CorregirMovimiento(valorConSignoAnterior, nota);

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

			await _notaContableRepository.DeleteByIdAsync(id, cancellationToken);
			await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _notaContableRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task<CuentaContable> ObtenerCuentaDelUsuarioAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken)
			=> Required(await _cuentaContableRepository.ObtenerDelUsuarioAsync(usuarioId, cuentaId, cancellationToken), cuentaId);
	}
}
