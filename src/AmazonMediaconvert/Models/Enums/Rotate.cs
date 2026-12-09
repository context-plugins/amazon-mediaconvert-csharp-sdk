using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Rotate to specify how the service rotates your video. You can choose automatic rotation or specify a rotation. You can specify a clockwise rotation of 0, 90, 180, or 270 degrees. If your input video container is .mov or .mp4 and your input has rotation metadata, you can choose Automatic to have the service rotate your video according to the rotation specified in the metadata. The rotation must be within one degree of 90, 180, or 270 degrees. If the rotation metadata specifies any other rotation, the service will default to no rotation. By default, the service does no rotation, even if your
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Rotate>))]
public sealed class Rotate : OpenStringEnum<Rotate>
{
    private Rotate(string value) : base(value)
    {
    }

    public static readonly Rotate Degree0 = new("DEGREE_0");

    public static readonly Rotate Degrees90 = new("DEGREES_90");

    public static readonly Rotate Degrees180 = new("DEGREES_180");

    public static readonly Rotate Degrees270 = new("DEGREES_270");

    public static readonly Rotate Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onDegree0,
        Func<TResult> onDegrees90,
        Func<TResult> onDegrees180,
        Func<TResult> onDegrees270,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Degree0 => onDegree0(),
            _ when this == Degrees90 => onDegrees90(),
            _ when this == Degrees180 => onDegrees180(),
            _ when this == Degrees270 => onDegrees270(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onDegree0,
        Action onDegrees90,
        Action onDegrees180,
        Action onDegrees270,
        Action onAuto,
        Action<string> otherwise)
    {
        if (this == Degree0) onDegree0();
        else if (this == Degrees90) onDegrees90();
        else if (this == Degrees180) onDegrees180();
        else if (this == Degrees270) onDegrees270();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
