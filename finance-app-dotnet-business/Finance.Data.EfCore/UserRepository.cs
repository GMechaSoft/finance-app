using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;

namespace Finance.Data.EfCore
{
	public sealed class UsuarioRepository : EfRepository<Usuario, UsuarioEntity, IContextoPrincipalEf>, IUsuarioRepository
	{
		public UsuarioRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, mapper, dateTimeProvider)
		{
		}

		public async Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default)
		{
			await ChageStateAsync(id, false, cancellationToken);
		}

		public async Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default)
		{
			await ChageStateAsync(id, true, cancellationToken);
		}

		private async Task ChageStateAsync(Guid id, bool state, CancellationToken cancellationToken = default)
		{
			if (id == Guid.Empty) throw new ArgumentNullException(nameof(id), "El id no puede estar vacío");
			var entryUser = await GetByIdAsync(id, cancellationToken) ?? throw new ApplicationException("Está intentando actualizar un registro que no existe");
			entryUser.ActualizarEstado(state);
			await SaveChangesAsync(cancellationToken);
		}

		public async Task<bool> ValidarUsuarioAsync(string userName, string encript, CancellationToken cancellationToken = default)
		{
			throw new NotImplementedException();
			//return await Context.Users.AnyAsync(x => x.NombreUsuario == userName && x.EsActivo == true && x.Contrasenia == encript, cancellationToken);
		}
	}
}
