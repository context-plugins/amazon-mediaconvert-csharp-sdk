using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ListBy>))]
public sealed class ListBy : OpenStringEnum<ListBy>
{
    private ListBy(string value) : base(value)
    {
    }

    public static readonly ListBy Name = new("NAME");

    public static readonly ListBy CreationDate = new("CREATION_DATE");

    public static readonly ListBy System = new("SYSTEM");

    public TResult Match<TResult>(Func<TResult> onName,
        Func<TResult> onCreationDate,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ when this == CreationDate => onCreationDate(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onName, Action onCreationDate, Action onSystem, Action<string> otherwise)
    {
        if (this == Name) onName();
        else if (this == CreationDate) onCreationDate();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
