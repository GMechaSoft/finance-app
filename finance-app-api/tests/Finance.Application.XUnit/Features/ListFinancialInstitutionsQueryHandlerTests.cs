using AutoMapper;
using Finance.Application.Features.FinancialInstitutions;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class ListFinancialInstitutionsQueryHandlerTests
{
	private sealed class FakeFinancialInstitutionService(params FinancialInstitution[] entities) : IFinancialInstitutionService
	{
		public Task<FinancialInstitution[]> ListAsync(CancellationToken cancellationToken = default) => Task.FromResult(entities);
	}

	[Fact]
	public async Task Handle_WhenCatalogHasEntities_ShouldReturnIdNameAndTypeInOrder()
	{
		// Arrange
		var bank = new FinancialInstitution(Guid.NewGuid(), "Bancolombia", FinancialInstitutionType.Bank);
		var cash = new FinancialInstitution(Guid.NewGuid(), "Efectivo", FinancialInstitutionType.Cash);
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<FinancialInstitutionMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		var handler = new ListFinancialInstitutionsQueryHandler(new FakeFinancialInstitutionService(bank, cash), mapper);

		// Act
		FinancialInstitutionDto[] dtos = await handler.Handle(new ListFinancialInstitutionsQuery(), CancellationToken.None);

		// Assert
		Assert.Equal(
			[(bank.Id, "Bancolombia", FinancialInstitutionType.Bank), (cash.Id, "Efectivo", FinancialInstitutionType.Cash)],
			dtos.Select(d => (d.Id, d.Name, d.Type)));
	}
}
