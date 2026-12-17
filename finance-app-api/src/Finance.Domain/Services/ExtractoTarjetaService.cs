using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IExtractoTarjetaService"/>
	[Service]
	public sealed class ExtractoTarjetaService : Service, IExtractoTarjetaService
	{
		private readonly ITarjetaCreditoService _tarjetaCreditoService;
		private readonly INotaContableService _notaContableService;

		/// <summary>Creates the service with the ones of cards and notes, and the logger.</summary>
		public ExtractoTarjetaService(ITarjetaCreditoService tarjetaCreditoService, INotaContableService notaContableService, ILoggerService logger)
			: base(logger)
		{
			_tarjetaCreditoService = tarjetaCreditoService;
			_notaContableService = notaContableService;
		}

		/// <inheritdoc />
		public async Task<ExtractoTarjeta> ObtenerAsync(Guid usuarioId, Guid cuentaId, DateOnly? fecha, DateOnly hoy, CancellationToken cancellationToken = default)
			=> (await LeerAsync(usuarioId, cuentaId, fecha, hoy, cancellationToken)).Extracto;

		/// <inheritdoc />
		public async Task<ExtractoTarjeta> RegistrarInteresesAsync(Guid usuarioId, Guid cuentaId, DateOnly? fecha, DateOnly hoy, CancellationToken cancellationToken = default)
		{
			var (extracto, notas) = await LeerAsync(usuarioId, cuentaId, fecha, hoy, cancellationToken);
			if (!extracto.EstaCerrado(hoy)) throw new ConflictException(MensajesDeValidacion.CorteAbierto);
			if (extracto.Intereses == extracto.InteresesRegistrados) return extracto;

			NotaContable? registrada = notas.SingleOrDefault(nota => nota.InteresesDelCorte == extracto.Corte);
			if (registrada is null)
				await _notaContableService.RegistrarAsync(usuarioId, NotaContable.DeIntereses(cuentaId, extracto.Corte, extracto.Intereses), cancellationToken);
			else if (extracto.Intereses == 0m)
				await _notaContableService.EliminarAsync(usuarioId, registrada.Id, cancellationToken);
			else
				await _notaContableService.ActualizarAsync(
					usuarioId, registrada.Id, extracto.Intereses, registrada.Tipo, registrada.Fecha, registrada.Comentario, registrada.CategoriaId, registrada.ConceptoId, plan: null, cancellationToken);

			return await ObtenerAsync(usuarioId, cuentaId, extracto.Corte, hoy, cancellationToken);
		}

		private async Task<(ExtractoTarjeta Extracto, NotaContable[] Notas)> LeerAsync(Guid usuarioId, Guid cuentaId, DateOnly? fecha, DateOnly hoy, CancellationToken cancellationToken)
		{
			var (cuenta, tarjeta) = await _tarjetaCreditoService.ObtenerRequeridaAsync(usuarioId, cuentaId, cancellationToken);
			NotaContable[] notas = await _notaContableService.ListarAsync(usuarioId, cuentaId, cancellationToken);
			DateOnly corte = fecha is DateOnly elegida ? tarjeta.CorteDe(elegida) : tarjeta.UltimoCorteCerrado(hoy);
			return (new ExtractoTarjeta(cuenta, tarjeta, notas, corte), notas);
		}
	}
}
