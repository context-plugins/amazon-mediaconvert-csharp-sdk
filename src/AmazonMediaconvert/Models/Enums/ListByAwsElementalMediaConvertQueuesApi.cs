using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ListByAwsElementalMediaConvertQueuesApi>))]
public sealed class ListByAwsElementalMediaConvertQueuesApi : OpenStringEnum<ListByAwsElementalMediaConvertQueuesApi>
{
    private ListByAwsElementalMediaConvertQueuesApi(string value) : base(value)
    {
    }

    public static readonly ListByAwsElementalMediaConvertQueuesApi Name = new("NAME");

    public static readonly ListByAwsElementalMediaConvertQueuesApi CreationDate = new("CREATION_DATE");

    public TResult Match<TResult>(Func<TResult> onName,
        Func<TResult> onCreationDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ when this == CreationDate => onCreationDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onName, Action onCreationDate, Action<string> otherwise)
    {
        if (this == Name) onName();
        else if (this == CreationDate) onCreationDate();
        else otherwise(Value);
    }
}
