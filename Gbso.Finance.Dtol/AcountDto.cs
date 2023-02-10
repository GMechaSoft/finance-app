using Gbso.Finance.Mol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gbso.Finance.Dtol
{
	public class AcountDto
	{
		public int Id { get; set; }
		public AcountType Type { get; set; }
		public float StartingAmount { get; set; }
		public int PersonId { get; set; }
	}
}
