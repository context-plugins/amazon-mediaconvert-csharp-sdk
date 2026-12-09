using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to ENABLED, an Apple HLS manifest will be generated for this output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteHlsManifest>))]
public sealed class WriteHlsManifest : OpenStringEnum<WriteHlsManifest>
{
    private WriteHlsManifest(string value) : base(value)
    {
    }

    public static readonly WriteHlsManifest Disabled = new("DISABLED");

    public static readonly WriteHlsManifest Enabled = new("ENABLED");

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
