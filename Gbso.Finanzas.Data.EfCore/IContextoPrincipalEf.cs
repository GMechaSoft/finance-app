using Clean.Sdk.Data.EfCore;
using Gbso.Finanzas.Domain;
using Gbso.Finanzas.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore
{
	public interface IContextoPrincipalEf : IEfDbContext
	{
		DbSet<Usuario> Users { get; set; }
		DbSet<Persona> People { get; set; }
		DbSet<Cuenta> Acounts { get; set; }
		DbSet<Nota> Notes { get; set; }
	}
}