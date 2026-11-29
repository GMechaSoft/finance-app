using Finance.Domain.Sdk.Ports;

namespace Finance.Infrastructure.Sdk.Providers
{
	internal sealed class DateTimeProvider : IDateTimeProvider
	{
		public TimeZoneInfo LocalTimeZone => TimeZoneInfo.Local;

		public DateTime UtcNow => DateTime.UtcNow;

		public DateTime Now => DateTime.Now;

		public DateTime Today => DateTime.Today;
	}
}
