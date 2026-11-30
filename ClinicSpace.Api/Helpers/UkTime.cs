namespace ClinicSpace.Api.Helpers;

/// <summary>
/// Booking times are UK local times (e.g. 09:00 means 9am at the clinic, including during
/// British Summer Time). This helper gives the current UK time to compare them against.
/// </summary>
public static class UkTime
{
    private static readonly TimeZoneInfo UkZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    public static DateTime Now() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, UkZone);
}
