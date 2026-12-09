using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specifies whether the pricing plan for your reserved queue is ACTIVE or EXPIRED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsElementalMediaConvertQueuesApi>))]
public sealed class StatusAwsElementalMediaConvertQueuesApi : OpenStringEnum<StatusAwsElementalMediaConvertQueuesApi>
{
    private StatusAwsElementalMediaConvertQueuesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsElementalMediaConvertQueuesApi Active = new("ACTIVE");

    public static readonly StatusAwsElementalMediaConvertQueuesApi Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onExpired, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onExpired, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
