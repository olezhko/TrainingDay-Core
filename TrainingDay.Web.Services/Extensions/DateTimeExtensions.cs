using System.Globalization;
using System.Text.RegularExpressions;

namespace TrainingDay.Web.Services.Extensions;

public partial class DateTimeExtensions
{
    // Real UTC offsets are between -12:00 and +14:00.
    private static readonly TimeSpan MaxOffset = TimeSpan.FromHours(14);

    /// <summary>
    /// Reads every zone format the mobile app has sent: "+03:00", "03:00", "03:00:00", "-05:00:00"
    /// and <see cref="TimeZoneInfo.DisplayName"/>, e.g. "(UTC+03:00) Minsk".
    /// </summary>
    public static bool TryParseClientZone(string? input, out TimeSpan result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var value = input.Trim();
        var displayName = DisplayNameZoneRegex().Match(value);
        if (displayName.Success)
        {
            // "(UTC) ..." has no offset part and means zero.
            value = displayName.Groups["offset"].Success ? displayName.Groups["offset"].Value : "+00:00";
        }

        // The colon check stops TimeSpan from reading a bare number as days.
        var parsed = TryParseZone(value, out var offset)
            || (value.Contains(':') && TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out offset));
        if (!parsed || offset.Duration() > MaxOffset)
        {
            return false;
        }

        result = offset;
        return true;
    }

    /// <summary>Formats an offset the way it is stored: "+03:00".</summary>
    public static string FormatZone(TimeSpan offset)
    {
        var sign = offset < TimeSpan.Zero ? "-" : "+";
        return sign + offset.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(@"^\((?:UTC|GMT)(?<offset>[+-]\d{2}:\d{2})?\)", RegexOptions.CultureInvariant)]
    private static partial Regex DisplayNameZoneRegex();

    public static bool TryParseZone(string input, out TimeSpan result)
    {
        result = default;

        if (string.IsNullOrEmpty(input))
            return false;

        if (!(input.StartsWith("+") || input.StartsWith("-")))
            return false;

        // Strip the sign for parsing
        var withoutSign = input.Substring(1);

        // Validate exact hh:mm
        if (!TimeSpan.TryParseExact(withoutSign, @"hh\:mm", null, out result))
            return false;

        // Restore sign for TimeSpan
        if (input.StartsWith("-"))
            result = -result;

        return true;
    }
}