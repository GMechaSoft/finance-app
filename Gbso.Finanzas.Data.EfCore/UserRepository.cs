using Clean.Sdk.Data.EfCore;
using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Domain;
using Gbso.Finanzas.Domain.Port.Repositoy;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore
{
	public sealed class UserRepository : EfRepository<Usuario, IContextoPrincipalEf>, IUsuarioRepository
	{

		public UserRepository(IContextoPrincipalEf context, Lazy<IDateTimeProvider> dateTimeProvider) : base(context, dateTimeProvider)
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
			return await Context.Users.AnyAsync(x => x.NombreUsuario == userName && x.EsActivo == true && x.Contrasenia == encript, cancellationToken);
		}
	}
}
