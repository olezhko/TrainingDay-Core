namespace TrainingDay.Web.Services.Notification;

/// <summary>Texts of the push notifications, per two-letter language code.</summary>
public interface IPushMessageLocalizer
{
    /// <summary>
    /// The text for <paramref name="key"/> in <paramref name="culture"/> ("en", "ru", ...). Falls back to English when the
    /// language or the key has no translation; null only for an unknown key.
    /// </summary>
    string? Get(string culture, string key);
}

public class PushMessageLocalizer : IPushMessageLocalizer
{
    // ключи ресурсов
    public const string WeightMessage = "WeightMessage";
    public const string WorkoutMessage = "WorkoutMessage";
    public const string AlarmMessageFormat = "AlarmMessageFormat";
    public const string NewsString = "NewsMessage";

    private readonly Dictionary<string, Dictionary<string, string>> resources;

    public PushMessageLocalizer()
    {
        // словарь для английского языка
        Dictionary<string, string> enDict = new Dictionary<string, string>
        {
            {WeightMessage, "Enter your new weight. Maybe something has changed." },
            {AlarmMessageFormat, "We remind you about the workout." },
            {WorkoutMessage, "You have not implemented a workout for a long time. Maybe today is that day?" },
            {NewsString, "News" }
        };
        // словарь для русского языка
        Dictionary<string, string> ruDict = new Dictionary<string, string>
        {
            {WeightMessage, "Введите свой новый вес. Возможно что-то изменилось." },
            {AlarmMessageFormat, "Напоминаем вам о тренировке." },
            {WorkoutMessage, "Вы давно не выполняли тренировку. Может сегодня тот день?" },
            {NewsString, "Новости" }
        };
        // словарь для немецкого языка
        Dictionary<string, string> deDict = new Dictionary<string, string>
        {
            {WeightMessage, "Gib dein neues Gewicht ein. Vielleicht hat sich etwas verändert." },
            {AlarmMessageFormat, "Wir erinnern dich an dein Training." },
            {WorkoutMessage, "Du hast lange kein Training mehr gemacht. Vielleicht ist heute der Tag?" },
            {NewsString, "Neuigkeiten" }
        };
        // создаем словарь ресурсов
        resources = new Dictionary<string, Dictionary<string, string>>
        {
            {"en", enDict },
            {"ru", ruDict },
            {"de", deDict }
        };
    }

    public string? Get(string culture, string key)
    {
        return Find(culture, key) ?? Find(FallbackCulture, key);
    }

    private const string FallbackCulture = "en";

    private string? Find(string culture, string key)
    {
        return resources.TryGetValue(culture, out var dictionary) && dictionary.TryGetValue(key, out var value)
            ? value
            : null;
    }
}
