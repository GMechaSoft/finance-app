using AutoMapper;
using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Data.EfCore.Entidades;
using Gbso.Finanzas.Domain.Modelo;
using Gbso.Finanzas.Domain.Port.Repositoy;

namespace Gbso.Finanzas.Data.EfCore
{
	public sealed class UserRepository : EfRepository<Usuario, UsuarioEntity, IContextoPrincipalEf>, IUsuarioRepository
	{
		public UserRepository(IContextoPrincipalEf context, Lazy<IMapper> mapper, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, mapper, dateTimeProvider)
		{
		}

		public async Task DeshabilitarAsync(int id, CancellationToken cancellationToken = default)
		{
			await ChageStateAsync(id, false, cancellationToken);
		}

		public async Task HabilitarAsync(int id, CancellationToken cancellationToken = default)
		{
			await ChageStateAsync(id, true, cancellationToken);
		}

		private async Task ChageStateAsync(int id, bool state, CancellationToken cancellationToken = default)
		{
			if (id < 1) throw new ArgumentNullException(nameof(id), "El id no puede ser 0");
			var entryUser = await GetByIdAsync(id, cancellationToken) ?? throw new ApplicationException("Está intentando actualizar un registro que no existe");
			entryUser.ActualizarEstado(state);
			await SaveChangesAsync(cancellationToken);
		}

		public async Task<bool> ValidateUserAsync(string userName, string encript, CancellationToken cancellationToken = default)
		{
			throw new NotImplementedException();
			//return await Context.Users.AnyAsync(x => x.NombreUsuario == userName && x.EsActivo == true && x.Contrasenia == encript, cancellationToken);
		}
	}
}
