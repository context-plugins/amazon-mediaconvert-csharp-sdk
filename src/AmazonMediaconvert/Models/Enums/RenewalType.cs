using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specifies whether the term of your reserved queue pricing plan is automatically extended (AUTO_RENEW) or expires (EXPIRE) at the end of the term.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RenewalType>))]
public sealed class RenewalType : OpenStringEnum<RenewalType>
{
    private RenewalType(string value) : base(value)
    {
    }

    public static readonly RenewalType AutoRenew = new("AUTO_RENEW");

    public static readonly RenewalType Expire = new("EXPIRE");

    public TResult Match<TResult>(Func<TResult> onAutoRenew, Func<TResult> onExpire, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutoRenew => onAutoRenew(),
            _ when this == Expire => onExpire(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoRenew, Action onExpire, Action<string> otherwise)
    {
        if (this == AutoRenew) onAutoRenew();
        else if (this == Expire) onExpire();
        else otherwise(Value);
    }
}
