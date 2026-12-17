using AutoMapper;
using Finance.Domain.Ports.Services;
using MediatR;

namespace Finance.Application.Features.FinancialInstitutions;

internal sealed class ListFinancialInstitutionsQueryHandler : IRequestHandler<ListFinancialInstitutionsQuery, FinancialInstitutionDto[]>
{
	private readonly IFinancialInstitutionService _financialInstitutionService;
	private readonly IMapper _mapper;

	public ListFinancialInstitutionsQueryHandler(IFinancialInstitutionService financialInstitutionService, IMapper mapper)
	{
		_financialInstitutionService = financialInstitutionService;
		_mapper = mapper;
	}

	public async Task<FinancialInstitutionDto[]> Handle(ListFinancialInstitutionsQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<FinancialInstitutionDto[]>(await _financialInstitutionService.ListAsync(cancellationToken));
}
