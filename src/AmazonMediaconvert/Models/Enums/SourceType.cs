using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Source to identify the format of your input captions. The service cannot auto-detect caption format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType Ancillary = new("ANCILLARY");

    public static readonly SourceType DvbSub = new("DVB_SUB");

    public static readonly SourceType Embedded = new("EMBEDDED");

    public static readonly SourceType Scte20 = new("SCTE20");

    public static readonly SourceType Scc = new("SCC");

    public static readonly SourceType Ttml = new("TTML");

    public static readonly SourceType Stl = new("STL");

    public static readonly SourceType Srt = new("SRT");

    public static readonly SourceType Smi = new("SMI");

    public static readonly SourceType SmpteTt = new("SMPTE_TT");

    public static readonly SourceType Teletext = new("TELETEXT");

    public static readonly SourceType NullSource = new("NULL_SOURCE");

    public static readonly SourceType Imsc = new("IMSC");

    public static readonly SourceType Webvtt = new("WEBVTT");

    public static readonly SourceType Tt3Gpp = new("TT_3GPP");

    public TResult Match<TResult>(Func<TResult> onAncillary,
        Func<TResult> onDvbSub,
        Func<TResult> onEmbedded,
        Func<TResult> onScte20,
        Func<TResult> onScc,
        Func<TResult> onTtml,
        Func<TResult> onStl,
        Func<TResult> onSrt,
        Func<TResult> onSmi,
        Func<TResult> onSmpteTt,
        Func<TResult> onTeletext,
        Func<TResult> onNullSource,
        Func<TResult> onImsc,
        Func<TResult> onWebvtt,
        Func<TResult> onTt3Gpp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ancillary => onAncillary(),
            _ when this == DvbSub => onDvbSub(),
            _ when this == Embedded => onEmbedded(),
            _ when this == Scte20 => onScte20(),
            _ when this == Scc => onScc(),
            _ when this == Ttml => onTtml(),
            _ when this == Stl => onStl(),
            _ when this == Srt => onSrt(),
            _ when this == Smi => onSmi(),
            _ when this == SmpteTt => onSmpteTt(),
            _ when this == Teletext => onTeletext(),
            _ when this == NullSource => onNullSource(),
            _ when this == Imsc => onImsc(),
            _ when this == Webvtt => onWebvtt(),
            _ when this == Tt3Gpp => onTt3Gpp(),
            _ => otherwise(Value)
        };

    public void Match(Action onAncillary,
        Action onDvbSub,
        Action onEmbedded,
        Action onScte20,
        Action onScc,
        Action onTtml,
        Action onStl,
        Action onSrt,
        Action onSmi,
        Action onSmpteTt,
        Action onTeletext,
        Action onNullSource,
        Action onImsc,
        Action onWebvtt,
        Action onTt3Gpp,
        Action<string> otherwise)
    {
        if (this == Ancillary) onAncillary();
        else if (this == DvbSub) onDvbSub();
        else if (this == Embedded) onEmbedded();
        else if (this == Scte20) onScte20();
        else if (this == Scc) onScc();
        else if (this == Ttml) onTtml();
        else if (this == Stl) onStl();
        else if (this == Srt) onSrt();
        else if (this == Smi) onSmi();
        else if (this == SmpteTt) onSmpteTt();
        else if (this == Teletext) onTeletext();
        else if (this == NullSource) onNullSource();
        else if (this == Imsc) onImsc();
        else if (this == Webvtt) onWebvtt();
        else if (this == Tt3Gpp) onTt3Gpp();
        else otherwise(Value);
    }
}
