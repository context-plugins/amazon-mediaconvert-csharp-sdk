using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to WHEN_POSSIBLE, input AAC audio will be passed through if it is present on the input. This detection is dynamic over the life of the transcode. Inputs that alternate between AAC and non-AAC content will have a consistent AAC output as the system alternates between passthrough and encoding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PassthroughControl>))]
public sealed class PassthroughControl : OpenStringEnum<PassthroughControl>
{
    private PassthroughControl(string value) : base(value)
    {
    }

    public static readonly PassthroughControl WhenPossible = new("WHEN_POSSIBLE");

    public static readonly PassthroughControl NoPassthrough = new("NO_PASSTHROUGH");

    public TResult Match<TResult>(Func<TResult> onWhenPossible,
        Func<TResult> onNoPassthrough,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WhenPossible => onWhenPossible(),
            _ when this == NoPassthrough => onNoPassthrough(),
            _ => otherwise(Value)
        };

    public void Match(Action onWhenPossible, Action onNoPassthrough, Action<string> otherwise)
    {
        if (this == WhenPossible) onWhenPossible();
        else if (this == NoPassthrough) onNoPassthrough();
        else otherwise(Value);
    }
}
