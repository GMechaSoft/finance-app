using System.Reflection;

namespace Finance.Application.Utilities
{
	/// <summary>
	/// Helper class for working with assemblies.
	/// </summary>
	public static class ApplicationAssemblyHelper
	{
		/// <summary>
		/// Gets the assembly that contains the current executing code.
		/// </summary>
		public static Assembly ApplicationAssembly => Assembly.GetExecutingAssembly();
	}
}
