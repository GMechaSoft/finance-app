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
	/// Implementation of <see cref="IUserRepository"/> with Dapper, on the table that EF Core creates.
	/// Each operation runs immediately, so <see cref="SaveChangesAsync"/> does nothing.
	/// It uses the same entity and the same mapper as the EF provider (<see cref="UserEntity"/>, <see cref="UserMapper"/>).
	/// </summary>
	internal sealed class UserRepository : IUserRepository
	{
		/// <summary>Must match <c>ToTable</c> in <c>UserConfiguration</c> (Finance.Data.EfCore).</summary>
		private const string TABLE = "Users";
		private const string COLUMNS = "Id, Name, UserName, Email, Password, IsActive";

		private static readonly UserMapper Mapper = UserMapper.Instance;
		private readonly SqlConnectionFactory _connectionFactory;

		public UserRepository(SqlConnectionFactory connectionFactory)
		{
			_connectionFactory = connectionFactory;
		}

		public async Task<User> SaveAsync(User model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			UserEntity entity = Mapper.ToEntity(model);
			// A newly created user has no Id: persistence assigns it and the user is returned rehydrated.
			if (entity.Id == Guid.Empty) entity.Id = Guid.NewGuid();
			const string sql = $"INSERT INTO {TABLE} ({COLUMNS}) VALUES (@Id, @Name, @UserName, @Email, @Password, @IsActive)";
			await ExecuteAsync(sql, entity, cancellationToken);
			return Mapper.ToModel(entity);
		}

		public async Task<User[]> GetAllAsync(CancellationToken cancellationToken = default)
		{
			const string sql = $"SELECT {COLUMNS} FROM {TABLE}";
			await using var connection = _connectionFactory.Create();
			var entities = await connection.QueryAsync<UserEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
			return entities.Select(Mapper.ToModel).ToArray();
		}

		public async Task<User?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			const string sql = $"SELECT {COLUMNS} FROM {TABLE} WHERE Id = @Id";
			await using var connection = _connectionFactory.Create();
			var entity = await connection.QuerySingleOrDefaultAsync<UserEntity>(
				new CommandDefinition(sql, new { Id = ToGuid(id) }, cancellationToken: cancellationToken));
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public async Task<User> UpdateAsync(User model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			const string sql = $@"UPDATE {TABLE}
				SET Name = @Name, UserName = @UserName, Email = @Email, Password = @Password, IsActive = @IsActive
				WHERE Id = @Id";
			int rows = await ExecuteAsync(sql, Mapper.ToEntity(model), cancellationToken);
			if (rows == 0) throw new NotFoundException(Messages.NotFoundException, nameof(User));
			return model;
		}

		public async Task<bool> DeleteAsync(User model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			return await DeleteByIdAsync(model.Id, cancellationToken);
		}

		public async Task<bool> DeleteByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			const string sql = $"DELETE FROM {TABLE} WHERE Id = @Id";
			return await ExecuteAsync(sql, new { Id = ToGuid(id) }, cancellationToken) > 0;
		}

		public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

		public async Task<User?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
		{
			// A user name never contains '@' (User validates it), so the identifier says which column to read.
			string sql = User.EsEmail(identifier)
				? $"SELECT {COLUMNS} FROM {TABLE} WHERE Email = @Identifier"
				: $"SELECT {COLUMNS} FROM {TABLE} WHERE UserName = @Identifier";
			await using var connection = _connectionFactory.Create();
			var entity = await connection.QuerySingleOrDefaultAsync<UserEntity>(
				new CommandDefinition(sql, new { Identifier = identifier }, cancellationToken: cancellationToken));
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default)
			=> ExistsAsync("UserName = @UserName", new { UserName = userName }, cancellationToken);

		public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
			=> ExistsAsync("Email = @Email", new { Email = email }, cancellationToken);

		public Task EnableAsync(Guid id, CancellationToken cancellationToken = default)
			=> ChangeStatusAsync(id, true, cancellationToken);

		public Task DisableAsync(Guid id, CancellationToken cancellationToken = default)
			=> ChangeStatusAsync(id, false, cancellationToken);

		private async Task ChangeStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken)
		{
			if (id == Guid.Empty) throw new ArgumentNullException(nameof(id), "The id cannot be empty");
			const string sql = $"UPDATE {TABLE} SET IsActive = @IsActive WHERE Id = @Id";
			int rows = await ExecuteAsync(sql, new { Id = id, IsActive = isActive }, cancellationToken);
			if (rows == 0) throw new NotFoundException(Messages.NotFoundException, nameof(User));
		}

		// condition: fixed SQL fragment defined in this class; values always travel as parameters.
		private async Task<bool> ExistsAsync(string condition, object parameters, CancellationToken cancellationToken)
		{
			string sql = $"SELECT CASE WHEN EXISTS (SELECT 1 FROM {TABLE} WHERE {condition}) THEN 1 ELSE 0 END";
			await using var connection = _connectionFactory.Create();
			return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
		}

		private async Task<int> ExecuteAsync(string sql, object parameters, CancellationToken cancellationToken)
		{
			await using var connection = _connectionFactory.Create();
			return await connection.ExecuteAsync(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
		}

		private static Guid ToGuid(object id) => id switch
		{
			Guid guid when guid != Guid.Empty => guid,
			null => throw new ArgumentNullException(nameof(id)),
			_ => throw new ArgumentException($"The id must be a non-empty {nameof(Guid)}", nameof(id))
		};
	}
}
