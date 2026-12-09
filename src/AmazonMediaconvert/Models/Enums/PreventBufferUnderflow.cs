using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether MediaConvert automatically attempts to prevent decoder buffer underflows in your transport stream output. Use if you are seeing decoder buffer underflows in your output and are unable to increase your transport stream's bitrate. For most workflows: We recommend that you keep the default value, Disabled. To prevent decoder buffer underflows in your output, when possible: Choose Enabled. Note that if MediaConvert prevents a decoder buffer underflow in your output, output video quality is reduced and your job will take longer to complete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreventBufferUnderflow>))]
public sealed class PreventBufferUnderflow : OpenStringEnum<PreventBufferUnderflow>
{
    private PreventBufferUnderflow(string value) : base(value)
    {
    }

    public static readonly PreventBufferUnderflow Disabled = new("DISABLED");

    public static readonly PreventBufferUnderflow Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
