using AutoMapper;
using Clean.Sdk.Domain.Ports;
using Finance.Application.Dtos;
using Finance.Domain.Models;
using Finance.Domain.Services;
using MediatR;

namespace Finance.Application.Handlers.Notas
{
	public sealed class RegistrarNotaContableCommandHandler : IRequestHandler<RegistrarNotaContableCommand, NotaDto>
	{
		private RegistrarNotaService RegistrarNotaService { get; }

		private IMapper Mapper { get; }

		public RegistrarNotaContableCommandHandler(RegistrarNotaService registrarNotaService, ILoggerService logger, IMapper mapper)
		{
			RegistrarNotaService = registrarNotaService;
			Mapper = mapper;
		}

		public async Task<NotaDto> Handle(RegistrarNotaContableCommand nota, CancellationToken cancellationToken = default)
		{
			var nuevaNota = Mapper.Map<RegistrarNotaContableCommand, NotaContable>(nota);
			var notaRegistrada = await RegistrarNotaService.RegistrarNotaAsync(nuevaNota, cancellationToken);
			var ResultadoNota = Mapper.Map<NotaContable, NotaDto>(notaRegistrada);
			return ResultadoNota;
		}
	}
}