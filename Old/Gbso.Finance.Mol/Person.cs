using Gbso.Finance.Mol.Contracts;

namespace Gbso.Finance.Mol
{
	public class Person : IEntity<int>
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? SecondName { get; set; }
		public string? SurName { get; set; }
		public string? SecondSurName { get; set; }
		public DateTime? CreatedDate { get; set; }
		public List<Acount>? Acounts { get; set; }
	}
}
