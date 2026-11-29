namespace Finance.Data.Sdk.Entities
{
	/// <summary>
	/// Persistence entity: a plain class that maps to a database table.
	/// It does not inherit from the domain model; an <see cref="Mappers.IEntityMapper{TModel, TEntity}"/>
	/// converts between both.
	/// </summary>
	public interface IDomainEntity
	{
	}
}
