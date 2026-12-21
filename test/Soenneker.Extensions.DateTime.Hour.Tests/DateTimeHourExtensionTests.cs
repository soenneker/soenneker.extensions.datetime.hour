using AwesomeAssertions;
using System;

namespace Soenneker.Extensions.DateTime.Hour.Tests;

public class DateTimeHourExtensionTests
{
    [Test]
    [Arguments(2024, 5, 20, 14, "America/New_York", "10:00 AM")]
    [Arguments(2024, 5, 20, 9, "America/New_York", "5:00 AM")]
    [Arguments(2024, 5, 20, 0, "America/Los_Angeles", "5:00 PM")]
    [Arguments(2024, 5, 20, 23, "America/Los_Angeles", "4:00 PM")]
    [Arguments(2024, 5, 20, 0, "Asia/Kolkata", "5:30 AM")]
    public void ToTzHourFormatFromUtc_ShouldReturnCorrectHourFormat(int year, int month, int day, int utcHour, string timeZoneId, string expected)
    {
        // Arrange
        System.DateTime utcNow = new System.DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
        System.TimeZoneInfo timeZoneInfo = System.TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

        // Act
        string result = utcNow.ToTzHourFormatFromUtc(utcHour, timeZoneInfo);

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void ToTzHoursFromUtc_wraps_positive_offsets_to_zero_through_twenty_three()
    {
        var utcNow = new System.DateTime(2024, 5, 20, 0, 0, 0, DateTimeKind.Utc);
        System.TimeZoneInfo tokyo = System.TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

        int result = utcNow.ToTzHoursFromUtc(23, tokyo);

        result.Should().Be(8);
    }

    [Test]
    public void Hour_conversion_uses_the_requested_instant_on_transition_days()
    {
        var midnight = new System.DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc);
        var eastern = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        midnight.ToTzHoursFromUtc(12, eastern).Should().Be(8);
        var west = TimeZoneInfo.CreateCustomTimeZone("West", TimeSpan.FromMinutes(-210), "West", "West");
        midnight.ToTzHoursFromUtc(1, west).Should().Be(21);
    }

    [Test]
    public void Utc_hour_conversion_preserves_rollover_for_out_of_day_hours()
    {
        var date = new System.DateTime(2024, 2, 29, 0, 0, 0, DateTimeKind.Unspecified);
        date.ToTzHoursFromUtc(-1, TimeZoneInfo.Utc).Should().Be(23);
        date.ToTzHoursFromUtc(24, TimeZoneInfo.Utc).Should().Be(0);
        date.ToTzHoursFromUtc(12, TimeZoneInfo.Utc).Should().Be(12);
    }

    [Test]
    public void Hour_labels_follow_mutable_culture_settings()
    {
        var saved = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            var culture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.InvariantCulture.Clone();
            System.Globalization.CultureInfo.CurrentCulture = culture;
            var value = new System.DateTime(2024, 2, 29, 0, 5, 0, System.DateTimeKind.Utc);
            value.ToHourFormat().Should().Be("12:05 AM");
            culture.DateTimeFormat.AMDesignator = "morning";
            culture.DateTimeFormat.TimeSeparator = ".";
            value.ToHourFormat().Should().Be("12.05 morning");
            culture.DateTimeFormat.TimeSeparator = "--";
            value.ToHourFormat().Should().Be("12--05 morning");
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = saved;
        }
    }
}
