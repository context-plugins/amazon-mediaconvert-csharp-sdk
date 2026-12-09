using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether this output's video uses the D10 syntax. Keep the default value to not use the syntax. Related settings: When you choose D10 for your MXF profile, you must also set this value to D10.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SyntaxMpeg2Settings>))]
public sealed class SyntaxMpeg2Settings : OpenStringEnum<SyntaxMpeg2Settings>
{
    private SyntaxMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly SyntaxMpeg2Settings Default = new("DEFAULT");

    public static readonly SyntaxMpeg2Settings D10 = new("D_10");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onD10, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == D10 => onD10(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onD10, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == D10) onD10();
        else otherwise(Value);
    }
}
