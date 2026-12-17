using Finance.Application.Features.FinancialInstitutions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers
{
	/// <summary>Catalog of financial entities (banks, digital wallets, cash), shared by every user and read-only.</summary>
	[ApiController]
	[Route("api/[controller]")]
	[Produces("application/json")]
	// Requires a session (fallback policy), like every other endpoint.
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class FinancialInstitutionController : ControllerBase
	{
		private readonly IMediator _mediator;

		/// <summary>Creates the controller with the mediator that dispatches its requests.</summary>
		public FinancialInstitutionController(IMediator mediator)
		{
			_mediator = mediator;
		}

		/// <summary>Lists the whole catalog, ordered by type and then by name.</summary>
		[HttpGet]
		[ProducesResponseType(typeof(FinancialInstitutionDto[]), StatusCodes.Status200OK)]
		public async Task<ActionResult<FinancialInstitutionDto[]>> List(CancellationToken cancellationToken)
			=> Ok(await _mediator.Send(new ListFinancialInstitutionsQuery(), cancellationToken));
	}
}
