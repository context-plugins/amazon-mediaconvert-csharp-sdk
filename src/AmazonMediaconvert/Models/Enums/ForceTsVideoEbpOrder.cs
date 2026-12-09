using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Keep the default value unless you know that your audio EBP markers are incorrectly appearing before your video EBP markers. To correct this problem, set this value to Force.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ForceTsVideoEbpOrder>))]
public sealed class ForceTsVideoEbpOrder : OpenStringEnum<ForceTsVideoEbpOrder>
{
    private ForceTsVideoEbpOrder(string value) : base(value)
    {
    }

    public static readonly ForceTsVideoEbpOrder Force = new("FORCE");

    public static readonly ForceTsVideoEbpOrder Default = new("DEFAULT");

    public TResult Match<TResult>(Func<TResult> onForce, Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Force => onForce(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onForce, Action onDefault, Action<string> otherwise)
    {
        if (this == Force) onForce();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
