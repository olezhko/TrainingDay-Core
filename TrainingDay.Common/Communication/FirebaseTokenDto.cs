using System.ComponentModel.DataAnnotations;

namespace TrainingDay.Common.Communication;

/// <summary>
/// Model to send Firebase token to server with user settings.
/// [Required] rejects empty and whitespace values, which the C# "required" keyword allows.
/// </summary>
public class FirebaseTokenDto
{
    [Required(AllowEmptyStrings = false)]
    public required string Token { get; set; }

    [Required(AllowEmptyStrings = false)]
    public required string Language { get; set; }

    [Required(AllowEmptyStrings = false)]
    public required string Zone { get; set; }
}