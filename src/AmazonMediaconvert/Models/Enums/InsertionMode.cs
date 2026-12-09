using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the type of motion graphic asset that you are providing for your overlay. You can choose either a .mov file or a series of .png files.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InsertionMode>))]
public sealed class InsertionMode : OpenStringEnum<InsertionMode>
{
    private InsertionMode(string value) : base(value)
    {
    }

    public static readonly InsertionMode Mov = new("MOV");

    public static readonly InsertionMode Png = new("PNG");

    public TResult Match<TResult>(Func<TResult> onMov, Func<TResult> onPng, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mov => onMov(),
            _ when this == Png => onPng(),
            _ => otherwise(Value)
        };

    public void Match(Action onMov, Action onPng, Action<string> otherwise)
    {
        if (this == Mov) onMov();
        else if (this == Png) onPng();
        else otherwise(Value);
    }
}
