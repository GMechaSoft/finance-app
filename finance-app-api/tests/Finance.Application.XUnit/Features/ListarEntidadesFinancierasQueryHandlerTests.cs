using AutoMapper;
using Finance.Application.Features.EntidadesFinancieras;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class ListarEntidadesFinancierasQueryHandlerTests
{
	private sealed class FakeEntidadFinancieraService(params EntidadFinanciera[] entidades) : IEntidadFinancieraService
	{
		public Task<EntidadFinanciera[]> ListarAsync(CancellationToken cancellationToken = default) => Task.FromResult(entidades);
	}

	[Fact]
	public async Task Handle_WhenCatalogHasEntities_ShouldReturnIdNameAndTypeInOrder()
	{
		// Arrange
		var banco = new EntidadFinanciera(Guid.NewGuid(), "Bancolombia", TipoEntidadFinanciera.Banco);
		var efectivo = new EntidadFinanciera(Guid.NewGuid(), "Efectivo", TipoEntidadFinanciera.Efectivo);
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<EntidadFinancieraMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		var handler = new ListarEntidadesFinancierasQueryHandler(new FakeEntidadFinancieraService(banco, efectivo), mapper);

		// Act
		EntidadFinancieraDto[] dtos = await handler.Handle(new ListarEntidadesFinancierasQuery(), CancellationToken.None);

		// Assert
		Assert.Equal(
			[(banco.Id, "Bancolombia", TipoEntidadFinanciera.Banco), (efectivo.Id, "Efectivo", TipoEntidadFinanciera.Efectivo)],
			dtos.Select(d => (d.Id, d.Nombre, d.Tipo)));
	}
}
