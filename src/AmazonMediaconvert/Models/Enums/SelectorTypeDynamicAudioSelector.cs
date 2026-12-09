using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify which audio tracks to dynamically select from your source. To select all audio tracks: Keep the default value, All tracks. To select all audio tracks with a specific language code: Choose Language code. When you do, you must also specify a language code under the Language code setting. If there is no matching Language code in your source, then no track will be selected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectorTypeDynamicAudioSelector>))]
public sealed class SelectorTypeDynamicAudioSelector : OpenStringEnum<SelectorTypeDynamicAudioSelector>
{
    private SelectorTypeDynamicAudioSelector(string value) : base(value)
    {
    }

    public static readonly SelectorTypeDynamicAudioSelector AllTracks = new("ALL_TRACKS");

    public static readonly SelectorTypeDynamicAudioSelector LanguageCode = new("LANGUAGE_CODE");

    public TResult Match<TResult>(Func<TResult> onAllTracks,
        Func<TResult> onLanguageCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllTracks => onAllTracks(),
            _ when this == LanguageCode => onLanguageCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllTracks, Action onLanguageCode, Action<string> otherwise)
    {
        if (this == AllTracks) onAllTracks();
        else if (this == LanguageCode) onLanguageCode();
        else otherwise(Value);
    }
}
