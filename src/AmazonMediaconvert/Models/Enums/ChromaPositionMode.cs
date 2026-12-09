using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the chroma sample positioning metadata for your H.264 or H.265 output. To have MediaConvert automatically determine chroma positioning: We recommend that you keep the default value, Auto. To specify center positioning: Choose Force center. To specify top left positioning: Choose Force top left.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChromaPositionMode>))]
public sealed class ChromaPositionMode : OpenStringEnum<ChromaPositionMode>
{
    private ChromaPositionMode(string value) : base(value)
    {
    }

    public static readonly ChromaPositionMode Auto = new("AUTO");

    public static readonly ChromaPositionMode ForceCenter = new("FORCE_CENTER");

    public static readonly ChromaPositionMode ForceTopLeft = new("FORCE_TOP_LEFT");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onForceCenter,
        Func<TResult> onForceTopLeft,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == ForceCenter => onForceCenter(),
            _ when this == ForceTopLeft => onForceTopLeft(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onForceCenter, Action onForceTopLeft, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == ForceCenter) onForceCenter();
        else if (this == ForceTopLeft) onForceTopLeft();
        else otherwise(Value);
    }
}
