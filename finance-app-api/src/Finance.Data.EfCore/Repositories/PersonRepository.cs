using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class PersonRepository : EfRepository<Person, PersonEntity, IMainEfContext>, IPersonRepository
	{
		public PersonRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, PersonMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Person?> GetForUserAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			PersonEntity? person = await Context.Set<PersonEntity>()
				.SingleOrDefaultAsync(p => p.Id == id && p.UserId == userId, cancellationToken);
			return person is null ? null : Mapper.ToModel(person);
		}

		public async Task<Person[]> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default)
		{
			PersonEntity[] persons = await Context.Set<PersonEntity>()
				.AsNoTracking()
				.Where(p => p.UserId == userId)
				.OrderBy(p => p.FirstSurname).ThenBy(p => p.Name)
				.ToArrayAsync(cancellationToken);
			return persons.Select(Mapper.ToModel).ToArray();
		}
	}
}
