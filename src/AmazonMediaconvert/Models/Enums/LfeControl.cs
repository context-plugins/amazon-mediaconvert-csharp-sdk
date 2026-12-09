using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When encoding 3/2 audio, controls whether the LFE channel is enabled
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LfeControl>))]
public sealed class LfeControl : OpenStringEnum<LfeControl>
{
    private LfeControl(string value) : base(value)
    {
    }

    public static readonly LfeControl Lfe = new("LFE");

    public static readonly LfeControl NoLfe = new("NO_LFE");

    public TResult Match<TResult>(Func<TResult> onLfe, Func<TResult> onNoLfe, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lfe => onLfe(),
            _ when this == NoLfe => onNoLfe(),
            _ => otherwise(Value)
        };

    public void Match(Action onLfe, Action onNoLfe, Action<string> otherwise)
    {
        if (this == Lfe) onLfe();
        else if (this == NoLfe) onNoLfe();
        else otherwise(Value);
    }
}
