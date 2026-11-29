namespace Finance.Data.Sdk.Mappers
{
	/// <summary>
	/// Converts between a domain model and its persistence entity.
	/// </summary>
	/// <typeparam name="TModel">The domain model.</typeparam>
	/// <typeparam name="TEntity">The persistence entity.</typeparam>
	public interface IEntityMapper<TModel, TEntity>
	{
		/// <summary>
		/// Copies the model into a new entity. A model that has not been saved yet keeps an empty id,
		/// so the persistence provider can assign one.
		/// </summary>
		TEntity ToEntity(TModel model);

		/// <summary>
		/// Rebuilds the model from a stored entity, using the model's rehydration constructor (no validation).
		/// </summary>
		TModel ToModel(TEntity entity);
	}
}
