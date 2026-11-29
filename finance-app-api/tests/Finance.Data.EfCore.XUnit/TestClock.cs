using Finance.Domain.Sdk.Ports;

namespace Finance.Data.EfCore.XUnit;

/// <summary>Reloj fijo para comprobar las fechas de auditoría.</summary>
internal sealed class TestClock : IDateTimeProvider
{
	public DateTime UtcNow { get; set; } = new(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
	public DateTime Now => UtcNow;
	public DateTime Today => UtcNow.Date;
	public TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
