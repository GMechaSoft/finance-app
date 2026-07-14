using Clean.Sdk.Domain.Ports;
using Finance.Data.Entities;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;
using static Dapper.SqlMapper;

namespace Finance.Data.Dapper.MSSQL
{
	public class UserRepository : Repository, IUsuarioRepository
	{
		private readonly string connectionString = "Data Source=.;Initial Catalog=exagonal_app_db;Integrated Security=true";
		public UserRepository()
		{
		}

		public async Task<Usuario> SaveAsync(Usuario entity, CancellationToken cancellationToken = default)
		{
			if (entity == null) throw new ArgumentNullException(nameof(entity));
			var query = @"INSERT INTO Users
						(Nombre, NombreUsuario, Contrasenia, EsActivo, CreatedDate)
						VALUES
						(@Nombre, @NombreUsuario, @Contrasenia, @EsActivo, @CreatedDate);
						SELECT SCOPE_IDENTITY()";
			Guid id;
			using (var connection = new SqlConnection(connectionString))
			{
				id = await connection.QuerySingleAsync<Guid>(query, entity);
			}
			var result = await GetByIdAsync(id, cancellationToken);
			return result!;
		}

		public async Task<Usuario[]> GetAllAsync(CancellationToken cancellationToken = default)
		{
			var query = @"SELECT
						Id, Nombre, NombreUsuario, Contrasenia, EsActivo, CreatedDate
						FROM Users";
			IEnumerable<UsuarioEntity> result;
			using (var connection = new SqlConnection(connectionString))
			{
				result = await connection.QueryAsync<UsuarioEntity>(query);
			}
			return result.ToArray();
		}

		public async Task<Usuario?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			if (id is null || id is not Guid || (Guid)id == Guid.Empty) throw new ArgumentNullException(nameof(id));
			var query = @"SELECT
						Id, Nombre, NombreUsuario, Contrasenia, EsActivo, CreatedDate
						FROM Users
						WHERE Id = @Id";
			UsuarioEntity result;
			using (var connection = new SqlConnection(connectionString))
			{
				result = await connection.QueryFirstOrDefaultAsync<UsuarioEntity>(query, new { Id = id });
			}
			return result;
		}

		public async Task<Usuario> UpdateAsync(Usuario entity, CancellationToken cancellationToken = default)
		{
			if (entity == null) throw new ArgumentNullException(nameof(entity));
			var entityResult = await GetByIdAsync(entity.Id, cancellationToken);
			if (entityResult == null) throw new ApplicationException("Está intentando actualizar un registro que no existe");

			var query = @"UPDATE Users
						SET
						Nombre = @Nombre,
						NombreUsuario = @NombreUsuario,
						Contrasenia = @Contrasenia,
						EsActivo = @EsActivo
						WHERE Id = @Id";

			using (var connection = new SqlConnection(connectionString))
			{
				await connection.QueryAsync(query, entity);
			}
			var result = await GetByIdAsync(entity.Id, cancellationToken);
			return result!;
		}

		public async Task<Usuario> UpdateAsync(Usuario entity, Expression<Func<Usuario, object>> @object, CancellationToken cancellationToken = default)
		{
			if (entity == null) throw new ArgumentNullException(nameof(entity));
			var entityResult = await GetByIdAsync(entity.Id, cancellationToken);
			if (entityResult == null) throw new ApplicationException("Está intentando actualizar un registro que no existe");
			var objectResult = @object?.Compile()?.Invoke(entity);
			if (objectResult == null) throw new ArgumentNullException(nameof(@object));
			var propperties = objectResult.GetType().GetProperties();
			objectResult = AddPropery(objectResult, "Id", entity.Id);
			var setters = propperties.Select(x => $"{x.Name} = @{x.Name}");
			var query = $@"UPDATE Users
						SET {string.Join(",", setters)}
						WHERE Id = @Id";
			using (var connection = new SqlConnection(connectionString))
			{
				await connection.QueryAsync(query, objectResult);
			}
			var result = await GetByIdAsync(entity.Id, cancellationToken);
			return result!;
		}

		public async Task<bool> DeleteAsync(Usuario entity, CancellationToken cancellationToken = default)
		{
			if (entity == null) throw new ArgumentNullException(nameof(entity));
			var query = @"DELETE
						FROM Users
						WHERE Id = @Id";
			int result;
			using (var connection = new SqlConnection(connectionString))
			{
				result = await connection.ExecuteAsync(query, new { entity.Id });
			}
			return result > 0;
		}

		public async Task<bool> DeleteByIdAsync(object id, CancellationToken cancellationToken)
		{
			throw new NotImplementedException();
		}

		public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			await Task.FromResult(0);
		}

		public Task<bool> ValidarUsuarioAsync(string nombreUsuario, string hash, CancellationToken cancellationToken = default)
		{
			throw new NotImplementedException();
		}

		public Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
		{
			throw new NotImplementedException();
		}

		public Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default)
		{
			throw new NotImplementedException();
		}

		public async Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default)
		{
			await ChangeStateAsync(id, true, cancellationToken);
		}

		public async Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default)
		{
			await ChangeStateAsync(id, false, cancellationToken);
		}

		private async Task ChangeStateAsync(Guid id, bool state, CancellationToken cancellationToken = default)
		{
			if (id == Guid.Empty) throw new ArgumentNullException(nameof(id), "El id no puede estar vacio");
			var entityResult = await GetByIdAsync(id, cancellationToken);
			if (entityResult == null) throw new ApplicationException("Está intentando actualizar un registro que no existe");
			var query = @"UPDATE Users SET EsActivo = @EsActivo
						WHERE Id = @Id";
			var @params = (object)new
			{
				Id = id,
				EsActivo = state,
			};
			using (var connection = new SqlConnection(connectionString))
			{
				await connection.ExecuteAsync(query, @params);
			}
		}

	}
}
