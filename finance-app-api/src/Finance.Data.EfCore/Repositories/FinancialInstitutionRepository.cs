using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class FinancialInstitutionRepository : IFinancialInstitutionRepository
	{
		private readonly IMainEfContext _context;

		public FinancialInstitutionRepository(IMainEfContext context)
		{
			_context = context;
		}

		public async Task<FinancialInstitution[]> ListAsync(CancellationToken cancellationToken = default)
		{
			FinancialInstitutionEntity[] entities = await _context.Set<FinancialInstitutionEntity>()
				.AsNoTracking()
				.OrderBy(entity => entity.Type).ThenBy(entity => entity.Name)
				.ToArrayAsync(cancellationToken);
			return entities.Select(FinancialInstitutionMapper.Instance.ToModel).ToArray();
		}

		public async Task<FinancialInstitution?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
		{
			FinancialInstitutionEntity? entity = await _context.Set<FinancialInstitutionEntity>()
				.AsNoTracking()
				.SingleOrDefaultAsync(e => e.Id == id, cancellationToken);
			return entity is null ? null : FinancialInstitutionMapper.Instance.ToModel(entity);
		}
	}
}
