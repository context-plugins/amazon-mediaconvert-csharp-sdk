using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you do frame rate conversion from 23.976 frames per second (fps) to 29.97 fps, and your output scan type is interlaced, you can optionally enable hard telecine to create a smoother picture. When you keep the default value, None, MediaConvert does a standard frame rate conversion to 29.97 without doing anything with the field polarity to create a smoother picture.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Telecine>))]
public sealed class Telecine : OpenStringEnum<Telecine>
{
    private Telecine(string value) : base(value)
    {
    }

    public static readonly Telecine None = new("NONE");

    public static readonly Telecine Hard = new("HARD");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onHard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Hard => onHard(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onHard, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Hard) onHard();
        else otherwise(Value);
    }
}
