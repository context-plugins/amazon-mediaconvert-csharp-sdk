using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Unless you need Omneon compatibility: Keep the default value, None. To make this output compatible with Omneon: Choose Omneon. When you do, MediaConvert increases the length of the 'elst' edit list atom. Note that this might cause file rejections when a recipient of the output file doesn't expect this extra padding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaddingControl>))]
public sealed class PaddingControl : OpenStringEnum<PaddingControl>
{
    private PaddingControl(string value) : base(value)
    {
    }

    public static readonly PaddingControl Omneon = new("OMNEON");

    public static readonly PaddingControl None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onOmneon, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Omneon => onOmneon(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onOmneon, Action onNone, Action<string> otherwise)
    {
        if (this == Omneon) onOmneon();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
