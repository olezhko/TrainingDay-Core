using TrainingDay.Web.Services.Extensions;

namespace TrainingDay.Web.Services.Tests.Extensions
{
    public class DateTimeExtensionsTests
    {
        [Theory]
        [InlineData("+00:00", 0, 0)]
        [InlineData("-00:00", 0, 0)]
        [InlineData("+03:00", 3, 0)]
        [InlineData("-12:30", -12, -30)]
        [InlineData("+23:59", 23, 59)]
        [InlineData("-23:59", -23, -59)]
        public void ValidOffsets_ShouldReturnTrue(string input, int expectedHours, int expectedMinutes)
        {
            var success = DateTimeExtensions.TryParseZone(input, out var result);

            Assert.True(success);
            Assert.Equal(expectedHours, result.Hours);
            Assert.Equal(expectedMinutes, result.Minutes);
        }

        [Theory]
        [InlineData("03:00")]     // Missing sign
        [InlineData("+-03:00")]   // Wrong sign
        [InlineData("+24:00")]    // Hour out of range
        [InlineData("-25:30")]    // Hour out of range
        [InlineData("+03:60")]    // Minute out of range
        [InlineData("+3:00")]     // Missing leading zero
        [InlineData("++03:00")]   // Double sign
        [InlineData("+0300")]     // Missing colon
        [InlineData("random")]    // Not a time
        [InlineData("")]
        [InlineData(null)]
        public void InvalidOffsets_ShouldReturnFalse(string input)
        {
            var success = DateTimeExtensions.TryParseZone(input, out var result);

            Assert.False(success);
        }

        [Theory]
        [InlineData("+03:00", "+03:00")]
        [InlineData("03:00", "+03:00")]
        [InlineData("03:00:00", "+03:00")]        // BaseUtcOffset.ToString()
        [InlineData("-05:00:00", "-05:00")]
        [InlineData("05:30:00", "+05:30")]
        [InlineData("00:00:00", "+00:00")]
        [InlineData("14:00:00", "+14:00")]
        [InlineData("(UTC+03:00) Minsk", "+03:00")] // TimeZoneInfo.DisplayName
        [InlineData("(UTC-03:30) Newfoundland", "-03:30")]
        [InlineData("(UTC) Coordinated Universal Time", "+00:00")]
        [InlineData("(GMT+02:00) Warsaw", "+02:00")]
        public void ClientZones_AreNormalized(string input, string expected)
        {
            Assert.True(DateTimeExtensions.TryParseClientZone(input, out var offset));
            Assert.Equal(expected, DateTimeExtensions.FormatZone(offset));
        }

        [Theory]
        [InlineData("Moscow Standard Time")]
        [InlineData("Europe/Minsk")]
        [InlineData("3")]              // TimeSpan would read this as three days
        [InlineData("23:00:00")]       // no such offset
        [InlineData("(UTC+99:00) Nowhere")]
        [InlineData(" ")]
        [InlineData("")]
        [InlineData(null)]
        public void UnreadableClientZones_ShouldReturnFalse(string? input)
        {
            Assert.False(DateTimeExtensions.TryParseClientZone(input, out _));
        }
    }
}