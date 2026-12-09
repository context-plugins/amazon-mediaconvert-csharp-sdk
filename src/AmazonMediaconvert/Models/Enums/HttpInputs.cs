using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Allow or disallow jobs that specify HTTP inputs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpInputs>))]
public sealed class HttpInputs : OpenStringEnum<HttpInputs>
{
    private HttpInputs(string value) : base(value)
    {
    }

    public static readonly HttpInputs Allowed = new("ALLOWED");

    public static readonly HttpInputs Disallowed = new("DISALLOWED");

    public TResult Match<TResult>(Func<TResult> onAllowed,
        Func<TResult> onDisallowed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allowed => onAllowed(),
            _ when this == Disallowed => onDisallowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowed, Action onDisallowed, Action<string> otherwise)
    {
        if (this == Allowed) onAllowed();
        else if (this == Disallowed) onDisallowed();
        else otherwise(Value);
    }
}
