using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether your DVB subtitles are standard or for hearing impaired. Choose hearing impaired if your subtitles include audio descriptions and dialogue. Choose standard if your subtitles include only dialogue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubtitlingType>))]
public sealed class SubtitlingType : OpenStringEnum<SubtitlingType>
{
    private SubtitlingType(string value) : base(value)
    {
    }

    public static readonly SubtitlingType HearingImpaired = new("HEARING_IMPAIRED");

    public static readonly SubtitlingType Standard = new("STANDARD");

    public TResult Match<TResult>(Func<TResult> onHearingImpaired,
        Func<TResult> onStandard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HearingImpaired => onHearingImpaired(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onHearingImpaired, Action onStandard, Action<string> otherwise)
    {
        if (this == HearingImpaired) onHearingImpaired();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
