using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the font that you want the service to use for your burn in captions when your input captions specify a font that MediaConvert doesn't support. When you set Fallback font to best match, or leave blank, MediaConvert uses a supported font that most closely matches the font that your input captions specify. When there are multiple unsupported fonts in your input captions, MediaConvert matches each font with the supported font that matches best. When you explicitly choose a replacement font, MediaConvert uses that font to replace all unsupported fonts from your input.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FallbackFont>))]
public sealed class FallbackFont : OpenStringEnum<FallbackFont>
{
    private FallbackFont(string value) : base(value)
    {
    }

    public static readonly FallbackFont BestMatch = new("BEST_MATCH");

    public static readonly FallbackFont MonospacedSansserif = new("MONOSPACED_SANSSERIF");

    public static readonly FallbackFont MonospacedSerif = new("MONOSPACED_SERIF");

    public static readonly FallbackFont ProportionalSansserif = new("PROPORTIONAL_SANSSERIF");

    public static readonly FallbackFont ProportionalSerif = new("PROPORTIONAL_SERIF");

    public TResult Match<TResult>(Func<TResult> onBestMatch,
        Func<TResult> onMonospacedSansserif,
        Func<TResult> onMonospacedSerif,
        Func<TResult> onProportionalSansserif,
        Func<TResult> onProportionalSerif,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BestMatch => onBestMatch(),
            _ when this == MonospacedSansserif => onMonospacedSansserif(),
            _ when this == MonospacedSerif => onMonospacedSerif(),
            _ when this == ProportionalSansserif => onProportionalSansserif(),
            _ when this == ProportionalSerif => onProportionalSerif(),
            _ => otherwise(Value)
        };

    public void Match(Action onBestMatch,
        Action onMonospacedSansserif,
        Action onMonospacedSerif,
        Action onProportionalSansserif,
        Action onProportionalSerif,
        Action<string> otherwise)
    {
        if (this == BestMatch) onBestMatch();
        else if (this == MonospacedSansserif) onMonospacedSansserif();
        else if (this == MonospacedSerif) onMonospacedSerif();
        else if (this == ProportionalSansserif) onProportionalSansserif();
        else if (this == ProportionalSerif) onProportionalSerif();
        else otherwise(Value);
    }
}
