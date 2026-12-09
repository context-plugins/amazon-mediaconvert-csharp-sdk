using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The action to take on copy and redistribution control XDS packets. If you select PASSTHROUGH, packets will not be changed. If you select STRIP, any packets will be removed in output captions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CopyProtectionAction>))]
public sealed class CopyProtectionAction : OpenStringEnum<CopyProtectionAction>
{
    private CopyProtectionAction(string value) : base(value)
    {
    }

    public static readonly CopyProtectionAction Passthrough = new("PASSTHROUGH");

    public static readonly CopyProtectionAction Strip = new("STRIP");

    public TResult Match<TResult>(Func<TResult> onPassthrough,
        Func<TResult> onStrip,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passthrough => onPassthrough(),
            _ when this == Strip => onStrip(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassthrough, Action onStrip, Action<string> otherwise)
    {
        if (this == Passthrough) onPassthrough();
        else if (this == Strip) onStrip();
        else otherwise(Value);
    }
}
