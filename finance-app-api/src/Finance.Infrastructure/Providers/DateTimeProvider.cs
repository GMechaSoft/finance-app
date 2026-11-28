using Finance.Domain.Ports;

namespace Finance.Infrastructure.Providers
{
	internal sealed class DateTimeProvider : IDateTimeProvider
	{
		public TimeZoneInfo LocalTimeZone => TimeZoneInfo.Local;

		public DateTime UtcNow => DateTime.UtcNow;

		public DateTime Now => DateTime.Now;

		public DateTime Today => DateTime.Today;
	}
}
