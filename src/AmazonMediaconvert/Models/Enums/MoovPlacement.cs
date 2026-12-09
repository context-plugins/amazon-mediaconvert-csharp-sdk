using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// To place the MOOV atom at the beginning of your output, which is useful for progressive downloading: Leave blank or choose Progressive download. To place the MOOV at the end of your output: Choose Normal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MoovPlacement>))]
public sealed class MoovPlacement : OpenStringEnum<MoovPlacement>
{
    private MoovPlacement(string value) : base(value)
    {
    }

    public static readonly MoovPlacement ProgressiveDownload = new("PROGRESSIVE_DOWNLOAD");

    public static readonly MoovPlacement Normal = new("NORMAL");

    public TResult Match<TResult>(Func<TResult> onProgressiveDownload,
        Func<TResult> onNormal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProgressiveDownload => onProgressiveDownload(),
            _ when this == Normal => onNormal(),
            _ => otherwise(Value)
        };

    public void Match(Action onProgressiveDownload, Action onNormal, Action<string> otherwise)
    {
        if (this == ProgressiveDownload) onProgressiveDownload();
        else if (this == Normal) onNormal();
        else otherwise(Value);
    }
}
