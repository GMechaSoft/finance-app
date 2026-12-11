using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Resources;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	/// <summary>EF Core repository of users.</summary>
	[Repository]
	public sealed class UsuarioRepository : EfRepository<Usuario, UsuarioEntity, IContextoPrincipalEf>, IUsuarioRepository
	{
		/// <summary>Creates the repository over the main context.</summary>
		public UsuarioRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, UsuarioMapper.Instance, dateTimeProvider)
		{
		}

		/// <inheritdoc />
		public Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default)
			=> CambiarEstadoAsync(id, activo: false, cancellationToken);

		/// <inheritdoc />
		public Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default)
			=> CambiarEstadoAsync(id, activo: true, cancellationToken);

		private async Task CambiarEstadoAsync(Guid id, bool activo, CancellationToken cancellationToken)
		{
			if (id == Guid.Empty) throw new ArgumentNullException(nameof(id), "El id no puede estar vacío");
			Usuario usuario = await GetByIdAsync(id, cancellationToken)
				?? throw new NotFoundException(Messages.NotFoundException, nameof(Usuario));
			if (activo) usuario.Activar();
			else usuario.Desactivar();
			await UpdateAsync(usuario, cancellationToken);
			await SaveChangesAsync(cancellationToken);
		}

		/// <inheritdoc />
		public Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
			=> Context.Set<UsuarioEntity>().AnyAsync(x => x.NombreUsuario == nombreUsuario, cancellationToken);

		/// <inheritdoc />
		public Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default)
			=> Context.Set<UsuarioEntity>().AnyAsync(x => x.Email == email, cancellationToken);

		/// <inheritdoc />
		public async Task<Usuario?> ObtenerPorIdentificadorAsync(string identificador, CancellationToken cancellationToken = default)
		{
			// A user name never contains '@' (Usuario validates it), so the identifier says which column to read.
			IQueryable<UsuarioEntity> usuarios = Context.Set<UsuarioEntity>().AsNoTracking();
			usuarios = Usuario.EsEmail(identificador)
				? usuarios.Where(x => x.Email == identificador)
				: usuarios.Where(x => x.NombreUsuario == identificador);
			UsuarioEntity? usuario = await usuarios.SingleOrDefaultAsync(cancellationToken);
			return usuario is null ? null : Mapper.ToModel(usuario);
		}
	}
}
