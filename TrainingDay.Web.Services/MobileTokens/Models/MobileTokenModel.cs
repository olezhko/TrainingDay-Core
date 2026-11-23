using System.Globalization;

namespace TrainingDay.Web.Services.MobileTokens.Models;

/// <summary>A device registered for push notifications.</summary>
public sealed record MobileTokenModel
{
    public int Id { get; init; }

    public required string Token { get; init; }

    public required string Language { get; init; }

    /// <summary>UTC offset of the device, e.g. "+03:00".</summary>
    public required string Zone { get; init; }

    /// <summary>UTC, last time the app was opened.</summary>
    public DateTime LastSend { get; init; }

    /// <summary>UTC, last workout.</summary>
    public DateTime LastWorkoutDateTime { get; init; }

    /// <summary>UTC, last body control (weight) entry.</summary>
    public DateTime LastBodyControlDateTime { get; init; }

    /// <summary>Two-letter code of <see cref="Language"/> ("ru-RU" → "ru"); empty when it is missing or not a culture name.</summary>
    public string ToLanguageCode()
    {
        if (string.IsNullOrWhiteSpace(Language))
        {
            return string.Empty;
        }

        try
        {
            return CultureInfo.GetCultureInfo(Language.Trim()).TwoLetterISOLanguageName;
        }
        catch (CultureNotFoundException)
        {
            return string.Empty;
        }
    }
}
