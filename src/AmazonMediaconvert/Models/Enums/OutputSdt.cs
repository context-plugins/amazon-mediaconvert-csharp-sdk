using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Selects method of inserting SDT information into output stream. "Follow input SDT" copies SDT information from input stream to output stream. "Follow input SDT if present" copies SDT information from input stream to output stream if SDT information is present in the input, otherwise it will fall back on the user-defined values. Enter "SDT Manually" means user will enter the SDT information. "No SDT" means output stream will not contain SDT information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputSdt>))]
public sealed class OutputSdt : OpenStringEnum<OutputSdt>
{
    private OutputSdt(string value) : base(value)
    {
    }

    public static readonly OutputSdt SdtFollow = new("SDT_FOLLOW");

    public static readonly OutputSdt SdtFollowIfPresent = new("SDT_FOLLOW_IF_PRESENT");

    public static readonly OutputSdt SdtManual = new("SDT_MANUAL");

    public static readonly OutputSdt SdtNone = new("SDT_NONE");

    public TResult Match<TResult>(Func<TResult> onSdtFollow,
        Func<TResult> onSdtFollowIfPresent,
        Func<TResult> onSdtManual,
        Func<TResult> onSdtNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SdtFollow => onSdtFollow(),
            _ when this == SdtFollowIfPresent => onSdtFollowIfPresent(),
            _ when this == SdtManual => onSdtManual(),
            _ when this == SdtNone => onSdtNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSdtFollow,
        Action onSdtFollowIfPresent,
        Action onSdtManual,
        Action onSdtNone,
        Action<string> otherwise)
    {
        if (this == SdtFollow) onSdtFollow();
        else if (this == SdtFollowIfPresent) onSdtFollowIfPresent();
        else if (this == SdtManual) onSdtManual();
        else if (this == SdtNone) onSdtNone();
        else otherwise(Value);
    }
}
