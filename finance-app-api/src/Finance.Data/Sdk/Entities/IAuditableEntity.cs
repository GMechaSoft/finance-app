namespace Finance.Data.Sdk.Entities
{
	/// <summary>
	/// Entity whose save date and last update date are recorded.
	/// The dates are not CLR properties: the persistence provider stores them as shadow properties,
	/// so neither the entity nor the domain model has to carry them.
	/// </summary>
	public interface IAuditableEntity : IDomainEntity
	{
	}
}
