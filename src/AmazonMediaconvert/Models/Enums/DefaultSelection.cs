using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify a fallback audio selector for this input. Use to ensure outputs have audio even when the audio selector you specify in your output is missing from the source. DEFAULT (Checked in the MediaConvert console): If your output settings specify an audio selector that does not exist in this input, MediaConvert uses this audio selector instead. This is useful when you have multiple inputs with a different number of audio tracks. NOT_DEFAULT (Unchecked in the MediaConvert console): MediaConvert will not fallback from any missing audio selector. Any output specifying a missing audio selector will
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultSelection>))]
public sealed class DefaultSelection : OpenStringEnum<DefaultSelection>
{
    private DefaultSelection(string value) : base(value)
    {
    }

    public static readonly DefaultSelection Default = new("DEFAULT");

    public static readonly DefaultSelection NotDefault = new("NOT_DEFAULT");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onNotDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == NotDefault => onNotDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onNotDefault, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == NotDefault) onNotDefault();
        else otherwise(Value);
    }
}
