using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The four character code for the uncompressed video.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Fourcc>))]
public sealed class Fourcc : OpenStringEnum<Fourcc>
{
    private Fourcc(string value) : base(value)
    {
    }

    public static readonly Fourcc I420 = new("I420");

    public static readonly Fourcc I422 = new("I422");

    public static readonly Fourcc I444 = new("I444");

    public TResult Match<TResult>(Func<TResult> onI420,
        Func<TResult> onI422,
        Func<TResult> onI444,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == I420 => onI420(),
            _ when this == I422 => onI422(),
            _ when this == I444 => onI444(),
            _ => otherwise(Value)
        };

    public void Match(Action onI420, Action onI422, Action onI444, Action<string> otherwise)
    {
        if (this == I420) onI420();
        else if (this == I422) onI422();
        else if (this == I444) onI444();
        else otherwise(Value);
    }
}
