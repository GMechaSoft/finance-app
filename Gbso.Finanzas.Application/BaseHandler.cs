using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Gbso.Finanzas.Application
{
	public abstract class BaseHandler
	{
		public ILogger<BaseHandler> Logger { get; set; }
		public IMapper Mapper { get; }

		public BaseHandler(IServiceProvider serviceProvider)
		{
			Logger = ActivatorUtilities.GetServiceOrCreateInstance<ILogger<BaseHandler>>(serviceProvider);
			Mapper = ActivatorUtilities.GetServiceOrCreateInstance<IMapper>(serviceProvider);
		}
	}
}
