using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Resources;

namespace Finance.Domain.Sdk.Services
{
	/// <summary>
	/// Base class for all domain services.
	/// </summary>
	public abstract class Service
	{
		/// <summary>
		/// The logger service instance.
		/// </summary>
		protected readonly ILoggerService Logger;

		/// <summary>
		/// Initializes a new instance of the <see cref="Service"/> class.
		/// </summary>
		/// <param name="logger">The logger service.</param>
		protected Service(ILoggerService logger)
		{
			Logger = logger;
		}

		/// <summary>
		/// Gets a model by its identifier, or fails when it does not exist.
		/// </summary>
		/// <typeparam name="TModel">The type of the domain model.</typeparam>
		/// <param name="repository">The repository that stores the model.</param>
		/// <param name="id">The identifier of the model.</param>
		/// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
		/// <returns>The stored model.</returns>
		/// <exception cref="NotFoundException">Thrown when no model has that identifier.</exception>
		protected static async Task<TModel> GetRequiredAsync<TModel>(IRepository<TModel> repository, Guid id, CancellationToken cancellationToken = default)
			where TModel : class, IDomainModel
		{
			ArgumentNullException.ThrowIfNull(repository);
			return Required(await repository.GetByIdAsync(id, cancellationToken), id);
		}

		/// <summary>
		/// Returns the model found by a lookup, or fails when the lookup found nothing.
		/// </summary>
		/// <typeparam name="TModel">The type of the domain model.</typeparam>
		/// <param name="model">The result of the lookup.</param>
		/// <param name="id">The identifier that was looked up, for the error message.</param>
		/// <returns>The model.</returns>
		/// <exception cref="NotFoundException">Thrown when <paramref name="model"/> is <see langword="null"/>.</exception>
		protected static TModel Required<TModel>(TModel? model, Guid id)
			where TModel : class, IDomainModel
			=> model ?? throw new NotFoundException(Messages.NotFoundByIdException, typeof(TModel).Name, id);
	}
}
