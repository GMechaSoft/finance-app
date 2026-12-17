using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IConceptoService"/>
	[Service]
	public sealed class ConceptoService : Service, IConceptoService
	{
		private readonly ICategoriaRepository _categoriaRepository;
		private readonly IConceptoRepository _conceptoRepository;
		private readonly INotaContableRepository _notaContableRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public ConceptoService(
			ICategoriaRepository categoriaRepository,
			IConceptoRepository conceptoRepository,
			INotaContableRepository notaContableRepository,
			ILoggerService logger)
			: base(logger)
		{
			_categoriaRepository = categoriaRepository;
			_conceptoRepository = conceptoRepository;
			_notaContableRepository = notaContableRepository;
		}

		/// <inheritdoc />
		public async Task<Concepto> RegistrarAsync(Guid usuarioId, Concepto concepto, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(concepto);
			await ObtenerCategoriaDelUsuarioAsync(usuarioId, concepto.CategoriaId, cancellationToken);
			await ValidarNombreLibreAsync(concepto, cancellationToken);

			Concepto registrado = await _conceptoRepository.SaveAsync(concepto, cancellationToken);
			await _conceptoRepository.SaveChangesAsync(cancellationToken);
			return registrado;
		}

		/// <inheritdoc />
		public async Task<Concepto[]> ListarAsync(Guid usuarioId, Guid? categoriaId = null, CancellationToken cancellationToken = default)
		{
			if (categoriaId is not Guid id) return await _conceptoRepository.ListarDelUsuarioAsync(usuarioId, cancellationToken);

			await ObtenerCategoriaDelUsuarioAsync(usuarioId, id, cancellationToken);
			return await _conceptoRepository.ObtenerPorCategoriaIdAsync(id, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Concepto> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, CancellationToken cancellationToken = default)
		{
			Concepto concepto = await ObtenerAsync(usuarioId, id, cancellationToken);
			concepto.Actualizar(nombre);
			await ValidarNombreLibreAsync(concepto, cancellationToken);
			return await GuardarAsync(concepto, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Concepto> CambiarEstadoAsync(Guid usuarioId, Guid id, bool activar, CancellationToken cancellationToken = default)
		{
			Concepto concepto = await ObtenerAsync(usuarioId, id, cancellationToken);
			if (activar) concepto.Activar();
			else concepto.Desactivar();
			return await GuardarAsync(concepto, cancellationToken);
		}

		/// <inheritdoc />
		public async Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			await ObtenerAsync(usuarioId, id, cancellationToken);
			if (await _notaContableRepository.ExistenPorConceptoIdAsync(id, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.ConceptoConNotas);

			await _conceptoRepository.DeleteByIdAsync(id, cancellationToken);
			await _conceptoRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task<Concepto> ObtenerAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
			=> Required(await _conceptoRepository.ObtenerDelUsuarioAsync(usuarioId, id, cancellationToken), id);

		private async Task ObtenerCategoriaDelUsuarioAsync(Guid usuarioId, Guid categoriaId, CancellationToken cancellationToken)
			=> Required(await _categoriaRepository.ObtenerDelUsuarioAsync(usuarioId, categoriaId, cancellationToken), categoriaId);

		private async Task ValidarNombreLibreAsync(Concepto concepto, CancellationToken cancellationToken)
		{
			if (await _conceptoRepository.ExisteNombreAsync(concepto.CategoriaId, concepto.Nombre, concepto.Id, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.ConceptoDuplicado);
		}

		private async Task<Concepto> GuardarAsync(Concepto concepto, CancellationToken cancellationToken)
		{
			Concepto actualizado = await _conceptoRepository.UpdateAsync(concepto, cancellationToken);
			await _conceptoRepository.SaveChangesAsync(cancellationToken);
			return actualizado;
		}
	}
}
