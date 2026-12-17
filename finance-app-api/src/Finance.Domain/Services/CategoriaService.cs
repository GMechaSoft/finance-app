using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICategoriaService"/>
	[Service]
	public sealed class CategoriaService : Service, ICategoriaService
	{
		private readonly ICategoriaRepository _categoriaRepository;
		private readonly IConceptoRepository _conceptoRepository;
		private readonly INotaContableRepository _notaContableRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public CategoriaService(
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
		public async Task<Categoria> RegistrarAsync(Categoria categoria, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(categoria);
			await ValidarNombreLibreAsync(categoria, cancellationToken);

			Categoria registrada = await _categoriaRepository.SaveAsync(categoria, cancellationToken);
			await _categoriaRepository.SaveChangesAsync(cancellationToken);
			return registrada;
		}

		/// <inheritdoc />
		public Task<Categoria[]> ListarAsync(Guid usuarioId, CancellationToken cancellationToken = default)
			=> _categoriaRepository.ListarDelUsuarioAsync(usuarioId, cancellationToken);

		/// <inheritdoc />
		public async Task<Categoria> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, CancellationToken cancellationToken = default)
		{
			Categoria categoria = await ObtenerAsync(usuarioId, id, cancellationToken);
			categoria.Actualizar(nombre);
			await ValidarNombreLibreAsync(categoria, cancellationToken);
			return await GuardarAsync(categoria, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Categoria> CambiarEstadoAsync(Guid usuarioId, Guid id, bool activar, CancellationToken cancellationToken = default)
		{
			Categoria categoria = await ObtenerAsync(usuarioId, id, cancellationToken);
			if (activar) categoria.Activar();
			else categoria.Desactivar();
			return await GuardarAsync(categoria, cancellationToken);
		}

		/// <inheritdoc />
		public async Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			await ObtenerAsync(usuarioId, id, cancellationToken);
			if (await _notaContableRepository.ExistenPorCategoriaIdAsync(id, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.CategoriaConNotas);

			// A note with a concept always has its category, so without notes in the category its concepts have none either.
			foreach (Concepto concepto in await _conceptoRepository.ObtenerPorCategoriaIdAsync(id, cancellationToken))
				await _conceptoRepository.DeleteByIdAsync(concepto.Id, cancellationToken);
			await _categoriaRepository.DeleteByIdAsync(id, cancellationToken);
			await _categoriaRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task<Categoria> ObtenerAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
			=> Required(await _categoriaRepository.ObtenerDelUsuarioAsync(usuarioId, id, cancellationToken), id);

		private async Task ValidarNombreLibreAsync(Categoria categoria, CancellationToken cancellationToken)
		{
			if (await _categoriaRepository.ExisteNombreAsync(categoria.UsuarioId, categoria.Nombre, categoria.Id, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.CategoriaDuplicada);
		}

		private async Task<Categoria> GuardarAsync(Categoria categoria, CancellationToken cancellationToken)
		{
			Categoria actualizada = await _categoriaRepository.UpdateAsync(categoria, cancellationToken);
			await _categoriaRepository.SaveChangesAsync(cancellationToken);
			return actualizada;
		}
	}
}
