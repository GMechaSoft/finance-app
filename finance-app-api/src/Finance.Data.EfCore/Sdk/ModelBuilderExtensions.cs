using Finance.Data.Sdk.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Sdk
{
	/// <summary>
	/// Model conventions shared by every context.
	/// </summary>
	public static class ModelBuilderExtensions
	{
		/// <summary>
		/// Adds the audit dates as shadow properties to every entity that implements <see cref="IAuditableEntity"/>:
		/// <see cref="IEfDbContext.SAVE_DATE_PROPERTY_NAME"/> (required) and <see cref="IEfDbContext.LAST_UPDATE_PROPERTY_NAME"/> (optional).
		/// Call it after the entity configurations are applied.
		/// </summary>
		/// <param name="modelBuilder">The model builder.</param>
		/// <returns>The same model builder.</returns>
		public static ModelBuilder AddAuditProperties(this ModelBuilder modelBuilder)
		{
			var auditableTypes = modelBuilder.Model.GetEntityTypes()
				.Select(entityType => entityType.ClrType)
				.Where(clrType => typeof(IAuditableEntity).IsAssignableFrom(clrType))
				.ToArray();

			foreach (Type clrType in auditableTypes)
			{
				modelBuilder.Entity(clrType).Property<DateTime>(IEfDbContext.SAVE_DATE_PROPERTY_NAME).IsRequired();
				modelBuilder.Entity(clrType).Property<DateTime?>(IEfDbContext.LAST_UPDATE_PROPERTY_NAME);
			}
			return modelBuilder;
		}
	}
}
