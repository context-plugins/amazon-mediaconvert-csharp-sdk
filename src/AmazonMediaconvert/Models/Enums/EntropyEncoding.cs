using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Entropy encoding mode. Use CABAC (must be in Main or High profile) or CAVLC.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntropyEncoding>))]
public sealed class EntropyEncoding : OpenStringEnum<EntropyEncoding>
{
    private EntropyEncoding(string value) : base(value)
    {
    }

    public static readonly EntropyEncoding Cabac = new("CABAC");

    public static readonly EntropyEncoding Cavlc = new("CAVLC");

    public TResult Match<TResult>(Func<TResult> onCabac, Func<TResult> onCavlc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cabac => onCabac(),
            _ when this == Cavlc => onCavlc(),
            _ => otherwise(Value)
        };

    public void Match(Action onCabac, Action onCavlc, Action<string> otherwise)
    {
        if (this == Cabac) onCabac();
        else if (this == Cavlc) onCavlc();
        else otherwise(Value);
    }
}
