using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ITarjetaCreditoService"/>
	[Service]
	public sealed class TarjetaCreditoService : Service, ITarjetaCreditoService
	{
		private readonly ICuentaContableRepository _cuentaContableRepository;
		private readonly ITarjetaCreditoRepository _tarjetaCreditoRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public TarjetaCreditoService(
			ICuentaContableRepository cuentaContableRepository,
			ITarjetaCreditoRepository tarjetaCreditoRepository,
			ILoggerService logger)
			: base(logger)
		{
			_cuentaContableRepository = cuentaContableRepository;
			_tarjetaCreditoRepository = tarjetaCreditoRepository;
		}

		/// <inheritdoc />
		public async Task<(CuentaContable Cuenta, TarjetaCredito? Tarjeta)> ObtenerAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default)
			=> (await ObtenerCuentaAsync(usuarioId, cuentaId, cancellationToken), await _tarjetaCreditoRepository.GetByIdAsync(cuentaId, cancellationToken));

		/// <inheritdoc />
		public async Task<(CuentaContable Cuenta, TarjetaCredito Tarjeta)> ObtenerRequeridaAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default)
		{
			var (cuenta, tarjeta) = await ObtenerAsync(usuarioId, cuentaId, cancellationToken);
			ValidarTipo(cuenta);
			return (cuenta, tarjeta ?? throw new ConflictException(MensajesDeValidacion.TarjetaSinDatos));
		}

		/// <inheritdoc />
		public async Task<(CuentaContable Cuenta, TarjetaCredito Tarjeta)> GuardarAsync(
			Guid usuarioId, Guid cuentaId, int? diaCorte, int? diaLimitePago, decimal? cupo, TasaIngresada? tasaCompras, TasaIngresada? tasaAvances, CancellationToken cancellationToken = default)
		{
			CuentaContable cuenta = await ObtenerCuentaAsync(usuarioId, cuentaId, cancellationToken);
			ValidarTipo(cuenta);

			TarjetaCredito? tarjeta = await _tarjetaCreditoRepository.GetByIdAsync(cuentaId, cancellationToken);
			if (tarjeta is null)
			{
				tarjeta = await _tarjetaCreditoRepository.SaveAsync(
					new TarjetaCredito(cuentaId, diaCorte, diaLimitePago, cupo, tasaCompras, tasaAvances), cancellationToken);
			}
			else
			{
				tarjeta.Actualizar(diaCorte, diaLimitePago, cupo, tasaCompras, tasaAvances);
				tarjeta = await _tarjetaCreditoRepository.UpdateAsync(tarjeta, cancellationToken);
			}

			await _tarjetaCreditoRepository.SaveChangesAsync(cancellationToken);
			return (cuenta, tarjeta);
		}

		/// <inheritdoc />
		public async Task EliminarAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default)
		{
			await ObtenerCuentaAsync(usuarioId, cuentaId, cancellationToken);
			await _tarjetaCreditoRepository.DeleteByIdAsync(cuentaId, cancellationToken);
			await _tarjetaCreditoRepository.SaveChangesAsync(cancellationToken);
		}

		private static void ValidarTipo(CuentaContable cuenta)
		{
			if (cuenta.Tipo != TipoCuenta.Credito) throw new ConflictException(MensajesDeValidacion.CuentaNoEsTarjeta);
		}

		private async Task<CuentaContable> ObtenerCuentaAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken)
			=> Required(await _cuentaContableRepository.ObtenerDelUsuarioAsync(usuarioId, cuentaId, cancellationToken), cuentaId);
	}
}
