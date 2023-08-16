namespace Gbso.Finanzas.Domain.Utilidades
{
	public static class ExtractorEnsamblados
	{
		/// <param name="NombreProyecto">ejemplo: nameof(Domain)</param>
		/// <param name="TipoAtributo">ejemplo typeof(ServicioAttribute)</param>
		/// <returns></returns>
		public static IEnumerable<Type> ObtenerEnsambladosPorProyectoYAtributo(string NombreProyecto, Type TipoAtributo)
		{
			var ensamblados = AppDomain.CurrentDomain.GetAssemblies()
				.Where(assembly =>
				{
					return assembly.FullName is null || assembly.FullName.Contains(NombreProyecto, StringComparison.InvariantCulture);
				})
				.SelectMany(x => x.GetTypes())
				.Where(x => x.CustomAttributes.Any(y => y.AttributeType == TipoAtributo));
			return ensamblados;
		}
	}
}


