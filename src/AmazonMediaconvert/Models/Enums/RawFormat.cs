using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enables LATM/LOAS AAC output. Note that if you use LATM/LOAS AAC in an output, you must choose "No container" for the output container.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RawFormat>))]
public sealed class RawFormat : OpenStringEnum<RawFormat>
{
    private RawFormat(string value) : base(value)
    {
    }

    public static readonly RawFormat LatmLoas = new("LATM_LOAS");

    public static readonly RawFormat None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onLatmLoas, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LatmLoas => onLatmLoas(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatmLoas, Action onNone, Action<string> otherwise)
    {
        if (this == LatmLoas) onLatmLoas();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
