using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Allow or disallow jobs that specify HTTPS inputs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpsInputs>))]
public sealed class HttpsInputs : OpenStringEnum<HttpsInputs>
{
    private HttpsInputs(string value) : base(value)
    {
    }

    public static readonly HttpsInputs Allowed = new("ALLOWED");

    public static readonly HttpsInputs Disallowed = new("DISALLOWED");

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
