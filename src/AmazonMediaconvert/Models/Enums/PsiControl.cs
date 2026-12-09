using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set PSI control for transport stream inputs to specify which data the demux process to scans. * Ignore PSI - Scan all PIDs for audio and video. * Use PSI - Scan only PSI data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PsiControl>))]
public sealed class PsiControl : OpenStringEnum<PsiControl>
{
    private PsiControl(string value) : base(value)
    {
    }

    public static readonly PsiControl IgnorePsi = new("IGNORE_PSI");

    public static readonly PsiControl UsePsi = new("USE_PSI");

    public TResult Match<TResult>(Func<TResult> onIgnorePsi, Func<TResult> onUsePsi, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IgnorePsi => onIgnorePsi(),
            _ when this == UsePsi => onUsePsi(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnorePsi, Action onUsePsi, Action<string> otherwise)
    {
        if (this == IgnorePsi) onIgnorePsi();
        else if (this == UsePsi) onUsePsi();
        else otherwise(Value);
    }
}
