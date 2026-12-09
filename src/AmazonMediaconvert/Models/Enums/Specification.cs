using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use MPEG-2 AAC instead of MPEG-4 AAC audio for raw or MPEG-2 Transport Stream containers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Specification>))]
public sealed class Specification : OpenStringEnum<Specification>
{
    private Specification(string value) : base(value)
    {
    }

    public static readonly Specification Mpeg2 = new("MPEG2");

    public static readonly Specification Mpeg4 = new("MPEG4");

    public TResult Match<TResult>(Func<TResult> onMpeg2, Func<TResult> onMpeg4, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mpeg2 => onMpeg2(),
            _ when this == Mpeg4 => onMpeg4(),
            _ => otherwise(Value)
        };

    public void Match(Action onMpeg2, Action onMpeg4, Action<string> otherwise)
    {
        if (this == Mpeg2) onMpeg2();
        else if (this == Mpeg4) onMpeg4();
        else otherwise(Value);
    }
}
