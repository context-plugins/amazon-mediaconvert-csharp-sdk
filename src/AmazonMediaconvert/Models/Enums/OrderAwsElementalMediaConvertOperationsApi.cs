using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. When you request lists of resources, you can specify whether they are sorted in ASCENDING or DESCENDING order. Default varies by resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderAwsElementalMediaConvertOperationsApi>))]
public sealed class OrderAwsElementalMediaConvertOperationsApi : OpenStringEnum<OrderAwsElementalMediaConvertOperationsApi>
{
    private OrderAwsElementalMediaConvertOperationsApi(string value) : base(value)
    {
    }

    public static readonly OrderAwsElementalMediaConvertOperationsApi Ascending = new("ASCENDING");

    public static readonly OrderAwsElementalMediaConvertOperationsApi Descending = new("DESCENDING");

    public TResult Match<TResult>(Func<TResult> onAscending,
        Func<TResult> onDescending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ascending => onAscending(),
            _ when this == Descending => onDescending(),
            _ => otherwise(Value)
        };

    public void Match(Action onAscending, Action onDescending, Action<string> otherwise)
    {
        if (this == Ascending) onAscending();
        else if (this == Descending) onDescending();
        else otherwise(Value);
    }
}
