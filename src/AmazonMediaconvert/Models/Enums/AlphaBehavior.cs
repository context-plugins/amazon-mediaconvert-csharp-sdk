using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Ignore this setting unless this input is a QuickTime animation with an alpha channel. Use this setting to create separate Key and Fill outputs. In each output, specify which part of the input MediaConvert uses. Leave this setting at the default value DISCARD to delete the alpha channel and preserve the video. Set it to REMAP_TO_LUMA to delete the video and map the alpha channel to the luma channel of your outputs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlphaBehavior>))]
public sealed class AlphaBehavior : OpenStringEnum<AlphaBehavior>
{
    private AlphaBehavior(string value) : base(value)
    {
    }

    public static readonly AlphaBehavior Discard = new("DISCARD");

    public static readonly AlphaBehavior RemapToLuma = new("REMAP_TO_LUMA");

    public TResult Match<TResult>(Func<TResult> onDiscard,
        Func<TResult> onRemapToLuma,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Discard => onDiscard(),
            _ when this == RemapToLuma => onRemapToLuma(),
            _ => otherwise(Value)
        };

    public void Match(Action onDiscard, Action onRemapToLuma, Action<string> otherwise)
    {
        if (this == Discard) onDiscard();
        else if (this == RemapToLuma) onRemapToLuma();
        else otherwise(Value);
    }
}
