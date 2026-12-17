using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICuentaContableService"/>
	[Service]
	public sealed class CuentaContableService : Service, ICuentaContableService
	{
		private readonly ICuentaContableRepository _cuentaContableRepository;
		private readonly IPersonaRepository _personaRepository;
		private readonly INotaContableRepository _notaContableRepository;
		private readonly IEntidadFinancieraRepository _entidadFinancieraRepository;
		private readonly ITarjetaCreditoRepository _tarjetaCreditoRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public CuentaContableService(
			ICuentaContableRepository cuentaContableRepository,
			IPersonaRepository personaRepository,
			INotaContableRepository notaContableRepository,
			IEntidadFinancieraRepository entidadFinancieraRepository,
			ITarjetaCreditoRepository tarjetaCreditoRepository,
			ILoggerService logger)
			: base(logger)
		{
			_cuentaContableRepository = cuentaContableRepository;
			_personaRepository = personaRepository;
			_notaContableRepository = notaContableRepository;
			_entidadFinancieraRepository = entidadFinancieraRepository;
			_tarjetaCreditoRepository = tarjetaCreditoRepository;
		}

		/// <inheritdoc />
		public async Task<CuentaContable> RegistrarAsync(Guid usuarioId, CuentaContable cuenta, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(cuenta);
			await ObtenerPersonaDelUsuarioAsync(usuarioId, cuenta.PersonaId, cancellationToken);
			await ValidarEntidadFinancieraAsync(cuenta.IdEntidadFinanciera, cancellationToken);

			CuentaContable registrada = await _cuentaContableRepository.SaveAsync(cuenta, cancellationToken);
			await _cuentaContableRepository.SaveChangesAsync(cancellationToken);
			return registrada;
		}

		/// <inheritdoc />
		public async Task<CuentaContable> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _cuentaContableRepository.ObtenerDelUsuarioAsync(usuarioId, id, cancellationToken), id);

		/// <inheritdoc />
		public async Task<CuentaContable[]> ListarAsync(Guid usuarioId, Guid? personaId = null, CancellationToken cancellationToken = default)
		{
			if (personaId is not Guid id) return await _cuentaContableRepository.ListarDelUsuarioAsync(usuarioId, cancellationToken);

			await ObtenerPersonaDelUsuarioAsync(usuarioId, id, cancellationToken);
			return await _cuentaContableRepository.ObtenerPorPersonaIdAsync(id, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<CuentaContable> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, TipoCuenta? tipo, Moneda? moneda, Guid? idEntidadFinanciera, DateOnly? fechaCorte, string? observacion, CancellationToken cancellationToken = default)
		{
			CuentaContable cuenta = await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			Guid entidadAnterior = cuenta.IdEntidadFinanciera;
			cuenta.Actualizar(nombre, tipo, moneda, idEntidadFinanciera, fechaCorte, observacion);
			if (cuenta.IdEntidadFinanciera != entidadAnterior)
				await ValidarEntidadFinancieraAsync(cuenta.IdEntidadFinanciera, cancellationToken);
			if (cuenta.Tipo != TipoCuenta.Credito && await _tarjetaCreditoRepository.GetByIdAsync(id, cancellationToken) is not null)
				throw new ConflictException(MensajesDeValidacion.CuentaConDatosDeTarjeta);

			CuentaContable actualizada = await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _cuentaContableRepository.SaveChangesAsync(cancellationToken);
			return actualizada;
		}

		/// <inheritdoc />
		public async Task<CuentaContable> RecalcularSaldoAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			CuentaContable cuenta = await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			decimal saldoAnterior = cuenta.Saldo;
			decimal suma = await _notaContableRepository.SumarMovimientosAsync(id, cancellationToken);
			if (!cuenta.RecalcularSaldo(suma)) return cuenta;

			Logger.LogWarning($"Balance of account {id} corrected from {saldoAnterior} to {cuenta.Saldo}");
			CuentaContable actualizada = await _cuentaContableRepository.UpdateAsync(cuenta, cancellationToken);
			await _cuentaContableRepository.SaveChangesAsync(cancellationToken);
			return actualizada;
		}

		/// <inheritdoc />
		public async Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			// The notes are the movements behind the balance: they must be deleted explicitly first (the FK is Restrict too).
			if (await _notaContableRepository.ExistenPorCuentaIdAsync(id, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.CuentaConNotas);

			await _tarjetaCreditoRepository.DeleteByIdAsync(id, cancellationToken);
			await _cuentaContableRepository.DeleteByIdAsync(id, cancellationToken);
			await _cuentaContableRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task ObtenerPersonaDelUsuarioAsync(Guid usuarioId, Guid personaId, CancellationToken cancellationToken)
			=> Required(await _personaRepository.ObtenerDelUsuarioAsync(usuarioId, personaId, cancellationToken), personaId);

		private async Task ValidarEntidadFinancieraAsync(Guid entidadId, CancellationToken cancellationToken)
			=> Required(await _entidadFinancieraRepository.ObtenerPorIdAsync(entidadId, cancellationToken), entidadId);
	}
}
