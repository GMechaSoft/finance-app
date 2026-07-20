using System.Reflection;

namespace Finance.Domain.Utilities
{
	/// <summary>
	/// Helper class for working with assemblies.
	/// </summary>
	public static class DomainAssemblyHelper
	{
		/// <summary>
		/// Gets the assembly that contains the current executing code.
		/// </summary>
		public static Assembly DomainAssembly => Assembly.GetExecutingAssembly();
	}
}
