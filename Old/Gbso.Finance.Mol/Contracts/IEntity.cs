namespace Gbso.Finance.Mol.Contracts
{
	public interface IEntity<TKey> 
	{
		public TKey Id { get; set; }
		DateTime? CreatedDate { get; set; }
	}
}
