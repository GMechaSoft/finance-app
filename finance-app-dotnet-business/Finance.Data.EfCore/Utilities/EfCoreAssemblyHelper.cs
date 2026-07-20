using System.Reflection;

namespace Finance.Data.EfCore.Utilities
{
	/// <summary>
	/// Helper class for working with assemblies.
	/// </summary>
	public static class EfCoreAssemblyHelper
	{
		/// <summary>
		/// Gets the assembly that contains the current executing code.
		/// </summary>
		public static Assembly EfCoreAssembly => Assembly.GetExecutingAssembly();
	}
}
