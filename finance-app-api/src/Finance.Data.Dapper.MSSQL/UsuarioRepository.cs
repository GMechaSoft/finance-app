using Dapper;
using Finance.Data.Dapper.MSSQL.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Resources;

namespace Finance.Data.Dapper.MSSQL
{
	/// <summary>
	/// Implementación de <see cref="IUsuarioRepository"/> con Dapper sobre la tabla que crea EF Core.
	/// Cada operación se ejecuta al momento, así que <see cref="SaveChangesAsync"/> no hace nada.
	/// Usa la misma entidad y el mismo mapper que el proveedor EF (<see cref="UsuarioEntity"/>, <see cref="UsuarioMapper"/>).
	/// </summary>
	internal sealed class UsuarioRepository : IUsuarioRepository
	{
		/// <summary>Debe coincidir con <c>ToTable</c> en <c>UsuarioConfiguration</c> (Finance.Data.EfCore).</summary>
		private const string TABLA = "Usuarios";
		private const string COLUMNAS = "Id, Nombre, NombreUsuario, Email, Contrasenia, EsActivo";

		private static readonly UsuarioMapper Mapper = UsuarioMapper.Instance;
		private readonly SqlConnectionFactory _connectionFactory;

		public UsuarioRepository(SqlConnectionFactory connectionFactory)
		{
			_connectionFactory = connectionFactory;
		}

		public async Task<Usuario> SaveAsync(Usuario model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			UsuarioEntity entity = Mapper.ToEntity(model);
			// Un usuario recién creado no trae Id: lo asigna la persistencia y se devuelve rehidratado.
			if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
			const string sql = $"INSERT INTO {TABLA} ({COLUMNAS}) VALUES (@Id, @Nombre, @NombreUsuario, @Email, @Contrasenia, @EsActivo)";
			await ExecuteAsync(sql, entity, cancellationToken);
			return Mapper.ToModel(entity);
		}

		public async Task<Usuario[]> GetAllAsync(CancellationToken cancellationToken = default)
		{
			const string sql = $"SELECT {COLUMNAS} FROM {TABLA}";
			await using var connection = _connectionFactory.Create();
			var entities = await connection.QueryAsync<UsuarioEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
			return entities.Select(Mapper.ToModel).ToArray();
		}

		public async Task<Usuario?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			const string sql = $"SELECT {COLUMNAS} FROM {TABLA} WHERE Id = @Id";
			await using var connection = _connectionFactory.Create();
			var entity = await connection.QuerySingleOrDefaultAsync<UsuarioEntity>(
				new CommandDefinition(sql, new { Id = ToGuid(id) }, cancellationToken: cancellationToken));
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public async Task<Usuario> UpdateAsync(Usuario model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			const string sql = $@"UPDATE {TABLA}
				SET Nombre = @Nombre, NombreUsuario = @NombreUsuario, Email = @Email, Contrasenia = @Contrasenia, EsActivo = @EsActivo
				WHERE Id = @Id";
			int filas = await ExecuteAsync(sql, Mapper.ToEntity(model), cancellationToken);
			if (filas == 0) throw new NotFoundException(Messages.NotFoundException, nameof(Usuario));
			return model;
		}

		public async Task<bool> DeleteAsync(Usuario model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			return await DeleteByIdAsync(model.Id, cancellationToken);
		}

		public async Task<bool> DeleteByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			const string sql = $"DELETE FROM {TABLA} WHERE Id = @Id";
			return await ExecuteAsync(sql, new { Id = ToGuid(id) }, cancellationToken) > 0;
		}

		public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

		public async Task<Usuario?> ObtenerPorIdentificadorAsync(string identificador, CancellationToken cancellationToken = default)
		{
			// A user name never contains '@' (Usuario validates it), so the identifier says which column to read.
			string sql = Usuario.EsEmail(identificador)
				? $"SELECT {COLUMNAS} FROM {TABLA} WHERE Email = @Identificador"
				: $"SELECT {COLUMNAS} FROM {TABLA} WHERE NombreUsuario = @Identificador";
			await using var connection = _connectionFactory.Create();
			var entity = await connection.QuerySingleOrDefaultAsync<UsuarioEntity>(
				new CommandDefinition(sql, new { Identificador = identificador }, cancellationToken: cancellationToken));
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
			=> ExisteAsync("NombreUsuario = @NombreUsuario", new { NombreUsuario = nombreUsuario }, cancellationToken);

		public Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default)
			=> ExisteAsync("Email = @Email", new { Email = email }, cancellationToken);

		public Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default)
			=> CambiarEstadoAsync(id, true, cancellationToken);

		public Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default)
			=> CambiarEstadoAsync(id, false, cancellationToken);

		private async Task CambiarEstadoAsync(Guid id, bool esActivo, CancellationToken cancellationToken)
		{
			if (id == Guid.Empty) throw new ArgumentNullException(nameof(id), "El id no puede estar vacío");
			const string sql = $"UPDATE {TABLA} SET EsActivo = @EsActivo WHERE Id = @Id";
			int filas = await ExecuteAsync(sql, new { Id = id, EsActivo = esActivo }, cancellationToken);
			if (filas == 0) throw new NotFoundException(Messages.NotFoundException, nameof(Usuario));
		}

		// condicion: fragmento SQL fijo definido en esta clase; los valores van siempre como parámetros.
		private async Task<bool> ExisteAsync(string condicion, object parametros, CancellationToken cancellationToken)
		{
			string sql = $"SELECT CASE WHEN EXISTS (SELECT 1 FROM {TABLA} WHERE {condicion}) THEN 1 ELSE 0 END";
			await using var connection = _connectionFactory.Create();
			return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(sql, parametros, cancellationToken: cancellationToken));
		}

		private async Task<int> ExecuteAsync(string sql, object parametros, CancellationToken cancellationToken)
		{
			await using var connection = _connectionFactory.Create();
			return await connection.ExecuteAsync(new CommandDefinition(sql, parametros, cancellationToken: cancellationToken));
		}

		private static Guid ToGuid(object id) => id switch
		{
			Guid guid when guid != Guid.Empty => guid,
			null => throw new ArgumentNullException(nameof(id)),
			_ => throw new ArgumentException($"El id debe ser un {nameof(Guid)} no vacío", nameof(id))
		};
	}
}
