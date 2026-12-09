using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Allow or disallow jobs that specify Amazon S3 inputs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3Inputs>))]
public sealed class S3Inputs : OpenStringEnum<S3Inputs>
{
    private S3Inputs(string value) : base(value)
    {
    }

    public static readonly S3Inputs Allowed = new("ALLOWED");

    public static readonly S3Inputs Disallowed = new("DISALLOWED");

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
