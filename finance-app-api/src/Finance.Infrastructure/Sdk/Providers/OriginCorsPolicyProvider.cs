using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace Finance.Infrastructure.Sdk.Providers
{
	/// <summary>
	/// Picks the CORS policy whose origin matches the request's <c>Origin</c> header. A request from any other
	/// origin gets no policy, so the response carries no CORS headers and the browser blocks it.
	/// </summary>
	/// <remarks>
	/// One <c>UseCors()</c> with this provider replaces one <c>UseCors(name)</c> per policy: the first CORS
	/// middleware in the pipeline answers every preflight, so later ones never apply.
	/// </remarks>
	internal sealed class OriginCorsPolicyProvider : ICorsPolicyProvider
	{
		private readonly IReadOnlyList<CorsPolicy> _policies;

		/// <summary>Creates the provider over policies that were already built and validated.</summary>
		/// <param name="policies">One policy per configured origin.</param>
		public OriginCorsPolicyProvider(IReadOnlyList<CorsPolicy> policies)
		{
			_policies = policies;
		}

		/// <inheritdoc />
		/// <remarks>The policy name is ignored: the origin decides the policy.</remarks>
		public Task<CorsPolicy?> GetPolicyAsync(HttpContext context, string? policyName)
		{
			string? origin = context.Request.Headers.Origin;
			CorsPolicy? policy = string.IsNullOrEmpty(origin) ? null : _policies.FirstOrDefault(p => p.IsOriginAllowed(origin));
			return Task.FromResult(policy);
		}
	}
}
