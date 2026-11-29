using Microsoft.Extensions.Logging;
using Finance.Domain.Sdk.Ports;

namespace Finance.Infrastructure.Sdk.Providers
{
	internal sealed class LoggerService : ILoggerService
	{
		private readonly ILogger<LoggerService> _logger;

		public LoggerService(ILogger<LoggerService> logger)
		{
			_logger = logger;
		}

		public void LogInformation(string message) => _logger.LogInformation("{Message}", message);

		public void LogWarning(string message) => _logger.LogWarning("{Message}", message);

		public void LogError(string message, Exception? ex = null) => _logger.LogError(ex, "{Message}", message);

		public void LogCritical(string message, Exception? ex = null) => _logger.LogCritical(ex, "{Message}", message);
	}
}
