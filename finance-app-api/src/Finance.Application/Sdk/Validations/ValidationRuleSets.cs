namespace Finance.Application.Sdk.Validations
{
	/// <summary>Names of the FluentValidation rule sets. Handlers include them explicitly, so a rule outside a rule set never runs.</summary>
	public static class ValidationRuleSets
	{
		/// <summary>Rules for the id only.</summary>
		public const string SOLO_ID = "SOLO_ID";
		/// <summary>Rules for every field except the id.</summary>
		public const string TODO_EXCEPTO_ID = "TODO_EXCEPTO_ID";
		/// <summary>Rules applied on create.</summary>
		public const string PARA_CREAR = "PARA_CREAR";
		/// <summary>Rules applied on update; they mirror the model's <c>Actualizar</c> method.</summary>
		public const string PARA_MODIFICAR = "PARA_MODIFICAR";
		/// <summary>Rules applied on delete.</summary>
		public const string PARA_ELIMINAR = "PARA_ELIMINAR";
	}
}
