using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Produces a bitstream compliant with SMPTE RP-2027.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Syntax>))]
public sealed class Syntax : OpenStringEnum<Syntax>
{
    private Syntax(string value) : base(value)
    {
    }

    public static readonly Syntax Default = new("DEFAULT");

    public static readonly Syntax Rp2027 = new("RP2027");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onRp2027, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Rp2027 => onRp2027(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onRp2027, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Rp2027) onRp2027();
        else otherwise(Value);
    }
}
