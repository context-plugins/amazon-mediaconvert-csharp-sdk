using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The action to take on content advisory XDS packets. If you select PASSTHROUGH, packets will not be changed. If you select STRIP, any packets will be removed in output captions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VchipAction>))]
public sealed class VchipAction : OpenStringEnum<VchipAction>
{
    private VchipAction(string value) : base(value)
    {
    }

    public static readonly VchipAction Passthrough = new("PASSTHROUGH");

    public static readonly VchipAction Strip = new("STRIP");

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
