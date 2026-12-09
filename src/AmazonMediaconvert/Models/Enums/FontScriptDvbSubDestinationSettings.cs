using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set Font script to Automatically determined, or leave blank, to automatically determine the font script in your input captions. Otherwise, set to Simplified Chinese (HANS) or Traditional Chinese (HANT) if your input font script uses Simplified or Traditional Chinese. Within your job settings, all of your DVB-Sub settings must be identical.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FontScriptDvbSubDestinationSettings>))]
public sealed class FontScriptDvbSubDestinationSettings : OpenStringEnum<FontScriptDvbSubDestinationSettings>
{
    private FontScriptDvbSubDestinationSettings(string value) : base(value)
    {
    }

    public static readonly FontScriptDvbSubDestinationSettings Automatic = new("AUTOMATIC");

    public static readonly FontScriptDvbSubDestinationSettings Hans = new("HANS");

    public static readonly FontScriptDvbSubDestinationSettings Hant = new("HANT");

    public TResult Match<TResult>(Func<TResult> onAutomatic,
        Func<TResult> onHans,
        Func<TResult> onHant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Hans => onHans(),
            _ when this == Hant => onHant(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onHans, Action onHant, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Hans) onHans();
        else if (this == Hant) onHant();
        else otherwise(Value);
    }
}
