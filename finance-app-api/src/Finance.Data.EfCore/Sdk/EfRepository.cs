using Finance.Data.Sdk.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Data.EfCore.Sdk
{
	/// <summary>
	/// Generic implementation of the repository pattern using Entity Framework Core.
	/// The domain model and the persistence entity are separate types: <typeparamref name="TEntity"/> is what
	/// EF Core tracks and stores, and <see cref="Mapper"/> converts it to and from <typeparamref name="TModel"/>.
	/// </summary>
	/// <typeparam name="TModel">The type of the domain model.</typeparam>
	/// <typeparam name="TEntity">The type of the database entity.</typeparam>
	/// <typeparam name="TContext">The type of the database context.</typeparam>
	public class EfRepository<TModel, TEntity, TContext> : IRepository<TModel>
		where TModel : class, IDomainModel
		where TEntity : class, IDomainEntity
		where TContext : IEfDbContext
	{
		/// <summary>The database context.</summary>
		protected TContext Context { get; }

		/// <summary>Converts between the domain model and the entity.</summary>
		protected IEntityMapper<TModel, TEntity> Mapper { get; }

		/// <summary>Clock used for the audit dates.</summary>
		protected IDateTimeProvider DateTimeProvider => _dateTimeProvider.Value;
		private readonly Lazy<IDateTimeProvider> _dateTimeProvider;

		/// <summary>
		/// Initializes a new instance of the <see cref="EfRepository{TModel, TEntity, TContext}"/> class.
		/// </summary>
		/// <param name="context">The database context.</param>
		/// <param name="mapper">Converts between the domain model and the entity.</param>
		/// <param name="dateTimeProvider">The date and time provider service.</param>
		public EfRepository(TContext context, IEntityMapper<TModel, TEntity> mapper, Lazy<IDateTimeProvider> dateTimeProvider)
		{
			Context = context;
			Mapper = mapper;
			_dateTimeProvider = dateTimeProvider;
		}

		/// <summary>
		/// Adds a new model. A model without id gets one from EF Core when it is added
		/// (a sequential Guid for Guid keys), so the returned model already carries it.
		/// The row is written on <see cref="SaveChangesAsync"/>.
		/// </summary>
		/// <param name="model">The model to save.</param>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>The model rehydrated from the added entity, with its id.</returns>
		public virtual async Task<TModel> SaveAsync(TModel model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			TEntity entity = Mapper.ToEntity(model);
			await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
			return Mapper.ToModel(entity);
		}

		/// <summary>
		/// Gets all models from the database.
		/// </summary>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>An array with every model.</returns>
		public virtual async Task<TModel[]> GetAllAsync(CancellationToken cancellationToken = default)
		{
			TEntity[] entities = await Context.Set<TEntity>().AsNoTracking().ToArrayAsync(cancellationToken);
			return entities.Select(Mapper.ToModel).ToArray();
		}

		/// <summary>
		/// Gets a model by its identifier.
		/// </summary>
		/// <param name="id">The identifier of the model.</param>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>The model if found; otherwise, null.</returns>
		public virtual async Task<TModel?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			TEntity? entity = await FindEntityAsync(id, cancellationToken);
			return entity is null ? null : Mapper.ToModel(entity);
		}

		/// <summary>
		/// Copies the model onto the stored entity. Only the columns whose value changed are updated,
		/// and the audit dates are kept. The row is written on <see cref="SaveChangesAsync"/>.
		/// </summary>
		/// <param name="model">The model to update.</param>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>The updated model.</returns>
		/// <exception cref="NotFoundException">Thrown when the model is not found in the database.</exception>
		public virtual async Task<TModel> UpdateAsync(TModel model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			TEntity entity = await FindEntityAsync(model.Id, cancellationToken)
				?? throw new NotFoundException(Messages.NotFoundException, typeof(TModel).Name);
			Context.Entry(entity).CurrentValues.SetValues(Mapper.ToEntity(model));
			return Mapper.ToModel(entity);
		}

		/// <summary>
		/// Deletes a model. The row is removed on <see cref="SaveChangesAsync"/>.
		/// </summary>
		/// <param name="model">The model to delete.</param>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>True if the model existed and was marked for deletion; otherwise, false.</returns>
		public virtual Task<bool> DeleteAsync(TModel model, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(model);
			return DeleteByIdAsync(model.Id, cancellationToken);
		}

		/// <summary>
		/// Deletes a model by its identifier. The row is removed on <see cref="SaveChangesAsync"/>.
		/// </summary>
		/// <param name="id">The identifier of the model to delete.</param>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>True if the model existed and was marked for deletion; otherwise, false.</returns>
		public virtual async Task<bool> DeleteByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(id);
			TEntity? entity = await FindEntityAsync(id, cancellationToken);
			if (entity is null) return false;
			EntityEntry<TEntity> entry = Context.Set<TEntity>().Remove(entity);
			return entry.State == EntityState.Deleted;
		}

		/// <summary>
		/// Writes every pending change. Entities that implement <see cref="IAuditableEntity"/> get their
		/// <see cref="IEfDbContext.SAVE_DATE_PROPERTY_NAME"/> or <see cref="IEfDbContext.LAST_UPDATE_PROPERTY_NAME"/>
		/// shadow property set.
		/// </summary>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			Context.ChangeTracker.DetectChanges();
			foreach (EntityEntry entry in Context.ChangeTracker.Entries().Where(e => e.Entity is IAuditableEntity))
			{
				if (entry.State == EntityState.Added)
				{
					entry.Property(IEfDbContext.SAVE_DATE_PROPERTY_NAME).CurrentValue = DateTimeProvider.UtcNow;
				}
				else if (entry.State == EntityState.Modified)
				{
					entry.Property(IEfDbContext.LAST_UPDATE_PROPERTY_NAME).CurrentValue = DateTimeProvider.UtcNow;
				}
			}
			await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// Finds the tracked entity with the given key, querying the database only if it is not tracked yet.
		/// </summary>
		protected async Task<TEntity?> FindEntityAsync(object id, CancellationToken cancellationToken = default)
		{
			return await Context.FindAsync<TEntity>(new[] { id }, cancellationToken);
		}
	}
}
