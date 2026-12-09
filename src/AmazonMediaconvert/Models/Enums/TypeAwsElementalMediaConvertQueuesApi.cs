using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specifies whether this on-demand queue is system or custom. System queues are built in. You can't modify or delete system queues. You can create and modify custom queues.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsElementalMediaConvertQueuesApi>))]
public sealed class TypeAwsElementalMediaConvertQueuesApi : OpenStringEnum<TypeAwsElementalMediaConvertQueuesApi>
{
    private TypeAwsElementalMediaConvertQueuesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsElementalMediaConvertQueuesApi System = new("SYSTEM");

    public static readonly TypeAwsElementalMediaConvertQueuesApi Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onSystem, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == System => onSystem(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystem, Action onCustom, Action<string> otherwise)
    {
        if (this == System) onSystem();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
