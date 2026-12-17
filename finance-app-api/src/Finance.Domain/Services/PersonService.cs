using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IPersonService"/>
	[Service]
	public sealed class PersonService : Service, IPersonService
	{
		private readonly IPersonRepository _personRepository;
		private readonly IAccountRepository _accountRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public PersonService(IPersonRepository personRepository, IAccountRepository accountRepository, ILoggerService logger)
			: base(logger)
		{
			_personRepository = personRepository;
			_accountRepository = accountRepository;
		}

		/// <inheritdoc />
		public async Task<Person> CreateAsync(Person person, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(person);
			Person registered = await _personRepository.SaveAsync(person, cancellationToken);
			await _personRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public async Task<Person> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _personRepository.GetForUserAsync(userId, id, cancellationToken), id);

		/// <inheritdoc />
		public Task<Person[]> ListAsync(Guid userId, CancellationToken cancellationToken = default)
			=> _personRepository.ListForUserAsync(userId, cancellationToken);

		/// <inheritdoc />
		public async Task<Person> UpdateAsync(Guid userId, Guid id, string? name, string? middleName, string? firstSurname, string? secondSurname, CancellationToken cancellationToken = default)
		{
			Person person = await GetByIdAsync(userId, id, cancellationToken);
			person.Update(name, middleName, firstSurname, secondSurname);
			Person updated = await _personRepository.UpdateAsync(person, cancellationToken);
			await _personRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			await GetByIdAsync(userId, id, cancellationToken);
			// Accounts keep the financial history: they must be deleted explicitly first (the FK is Restrict too).
			if (await _accountRepository.AnyByPersonIdAsync(id, cancellationToken))
				throw new ConflictException(ValidationMessages.PersonHasAccounts);

			await _personRepository.DeleteByIdAsync(id, cancellationToken);
			await _personRepository.SaveChangesAsync(cancellationToken);
		}
	}
}
