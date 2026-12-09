using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the loudness measurement mode for your audio content. For music or advertisements: We recommend that you keep the default value, Program. For speech or other content: We recommend that you choose Anchor. When you do, MediaConvert optimizes the loudness of your output for clarify by applying speech gates.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LoudnessMeasurementMode>))]
public sealed class LoudnessMeasurementMode : OpenStringEnum<LoudnessMeasurementMode>
{
    private LoudnessMeasurementMode(string value) : base(value)
    {
    }

    public static readonly LoudnessMeasurementMode Program = new("PROGRAM");

    public static readonly LoudnessMeasurementMode Anchor = new("ANCHOR");

    public TResult Match<TResult>(Func<TResult> onProgram, Func<TResult> onAnchor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Program => onProgram(),
            _ when this == Anchor => onAnchor(),
            _ => otherwise(Value)
        };

    public void Match(Action onProgram, Action onAnchor, Action<string> otherwise)
    {
        if (this == Program) onProgram();
        else if (this == Anchor) onAnchor();
        else otherwise(Value);
    }
}
