using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>The id of a loan is the one of its account, so the owner is checked by reading the account first.</remarks>
	public interface ILoanRepository : IRepository<Loan>
	{
	}
}
