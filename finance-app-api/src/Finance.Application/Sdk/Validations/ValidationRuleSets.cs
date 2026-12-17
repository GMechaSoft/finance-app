namespace Finance.Application.Sdk.Validations
{
	/// <summary>Names of the FluentValidation rule sets. Handlers include them explicitly, so a rule outside a rule set never runs.</summary>
	public static class ValidationRuleSets
	{
		/// <summary>Rules for the id only.</summary>
		public const string ID_ONLY = "ID_ONLY";
		/// <summary>Rules for every field except the id.</summary>
		public const string ALL_EXCEPT_ID = "ALL_EXCEPT_ID";
		/// <summary>Rules applied on create.</summary>
		public const string FOR_CREATE = "FOR_CREATE";
		/// <summary>Rules applied on update; they mirror the model's <c>Update</c> method.</summary>
		public const string FOR_UPDATE = "FOR_UPDATE";
		/// <summary>Rules applied on delete.</summary>
		public const string FOR_DELETE = "FOR_DELETE";
	}
}
