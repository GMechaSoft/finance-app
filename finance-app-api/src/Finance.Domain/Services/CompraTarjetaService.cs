using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICompraTarjetaService"/>
	/// <remarks>The notes service stores the note, its instalments and the balance in one unit of work.</remarks>
	[Service]
	public sealed class CompraTarjetaService : Service, ICompraTarjetaService
	{
		private readonly ITarjetaCreditoService _tarjetaCreditoService;
		private readonly INotaContableService _notaContableService;

		/// <summary>Creates the service with the ones of cards and notes, and the logger.</summary>
		public CompraTarjetaService(ITarjetaCreditoService tarjetaCreditoService, INotaContableService notaContableService, ILoggerService logger)
			: base(logger)
		{
			_tarjetaCreditoService = tarjetaCreditoService;
			_notaContableService = notaContableService;
		}

		/// <inheritdoc />
		public async Task<CompraTarjeta[]> ListarAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default)
		{
			TarjetaCredito tarjeta = await _tarjetaCreditoService.ObtenerRequeridaAsync(usuarioId, cuentaId, cancellationToken);
			NotaContable[] notas = await _notaContableService.ListarAsync(usuarioId, cuentaId, cancellationToken);
			return notas.Where(CompraTarjeta.EsCompra).Select(nota => new CompraTarjeta(nota, tarjeta)).ToArray();
		}

		/// <inheritdoc />
		public async Task<CompraTarjeta> RegistrarAsync(
			Guid usuarioId, Guid cuentaId, decimal? valor, DateOnly? fecha, string? descripcion, PlanIngresado plan, Guid? categoriaId, Guid? conceptoId, CancellationToken cancellationToken = default)
		{
			TarjetaCredito tarjeta = await _tarjetaCreditoService.ObtenerRequeridaAsync(usuarioId, cuentaId, cancellationToken);
			var nota = new NotaContable(valor, TipoNota.Debito, fecha, descripcion, cuentaId, categoriaId, conceptoId, ConTasa(plan, tarjeta));
			return new CompraTarjeta(await _notaContableService.RegistrarAsync(usuarioId, nota, cancellationToken), tarjeta);
		}

		/// <inheritdoc />
		public async Task<CompraTarjeta> ActualizarAsync(
			Guid usuarioId, Guid id, decimal? valor, DateOnly? fecha, string? descripcion, PlanIngresado plan, Guid? categoriaId, Guid? conceptoId, CancellationToken cancellationToken = default)
		{
			NotaContable nota = await _notaContableService.ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			TarjetaCredito tarjeta = await _tarjetaCreditoService.ObtenerRequeridaAsync(usuarioId, nota.CuentaId, cancellationToken);
			if (!CompraTarjeta.EsCompra(nota)) throw new ConflictException(MensajesDeValidacion.MovimientoNoEsCompra);

			nota = await _notaContableService.ActualizarAsync(
				usuarioId, id, valor, nota.Tipo, fecha, descripcion, categoriaId, conceptoId, ConTasa(plan, tarjeta), cancellationToken);
			return new CompraTarjeta(nota, tarjeta);
		}

		private static PlanIngresado ConTasa(PlanIngresado plan, TarjetaCredito tarjeta)
			=> plan with { TasaMensual = plan.TasaMensual ?? tarjeta.TasaMensual(plan.EsAvance ?? false) };
	}
}
