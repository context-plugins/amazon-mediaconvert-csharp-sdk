using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The length of the term of your reserved queue pricing plan commitment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Commitment>))]
public sealed class Commitment : OpenStringEnum<Commitment>
{
    private Commitment(string value) : base(value)
    {
    }

    public static readonly Commitment OneYear = new("ONE_YEAR");

    public TResult Match<TResult>(Func<TResult> onOneYear, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneYear => onOneYear(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneYear, Action<string> otherwise)
    {
        if (this == OneYear) onOneYear();
        else otherwise(Value);
    }
}
