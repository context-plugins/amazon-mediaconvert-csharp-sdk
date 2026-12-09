using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the format for this set of captions on this output. The default format is embedded without SCTE-20. Note that your choice of video output container constrains your choice of output captions format. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/captions-support-tables.html. If you are using SCTE-20 and you want to create an output that complies with the SCTE-43 spec, choose SCTE-20 plus embedded. To create a non-compliant output where the embedded captions come first, choose Embedded plus SCTE-20.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType BurnIn = new("BURN_IN");

    public static readonly DestinationType DvbSub = new("DVB_SUB");

    public static readonly DestinationType Embedded = new("EMBEDDED");

    public static readonly DestinationType EmbeddedPlusScte20 = new("EMBEDDED_PLUS_SCTE20");

    public static readonly DestinationType Imsc = new("IMSC");

    public static readonly DestinationType Scte20PlusEmbedded = new("SCTE20_PLUS_EMBEDDED");

    public static readonly DestinationType Scc = new("SCC");

    public static readonly DestinationType Srt = new("SRT");

    public static readonly DestinationType Smi = new("SMI");

    public static readonly DestinationType Teletext = new("TELETEXT");

    public static readonly DestinationType Ttml = new("TTML");

    public static readonly DestinationType Webvtt = new("WEBVTT");

    public TResult Match<TResult>(Func<TResult> onBurnIn,
        Func<TResult> onDvbSub,
        Func<TResult> onEmbedded,
        Func<TResult> onEmbeddedPlusScte20,
        Func<TResult> onImsc,
        Func<TResult> onScte20PlusEmbedded,
        Func<TResult> onScc,
        Func<TResult> onSrt,
        Func<TResult> onSmi,
        Func<TResult> onTeletext,
        Func<TResult> onTtml,
        Func<TResult> onWebvtt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BurnIn => onBurnIn(),
            _ when this == DvbSub => onDvbSub(),
            _ when this == Embedded => onEmbedded(),
            _ when this == EmbeddedPlusScte20 => onEmbeddedPlusScte20(),
            _ when this == Imsc => onImsc(),
            _ when this == Scte20PlusEmbedded => onScte20PlusEmbedded(),
            _ when this == Scc => onScc(),
            _ when this == Srt => onSrt(),
            _ when this == Smi => onSmi(),
            _ when this == Teletext => onTeletext(),
            _ when this == Ttml => onTtml(),
            _ when this == Webvtt => onWebvtt(),
            _ => otherwise(Value)
        };

    public void Match(Action onBurnIn,
        Action onDvbSub,
        Action onEmbedded,
        Action onEmbeddedPlusScte20,
        Action onImsc,
        Action onScte20PlusEmbedded,
        Action onScc,
        Action onSrt,
        Action onSmi,
        Action onTeletext,
        Action onTtml,
        Action onWebvtt,
        Action<string> otherwise)
    {
        if (this == BurnIn) onBurnIn();
        else if (this == DvbSub) onDvbSub();
        else if (this == Embedded) onEmbedded();
        else if (this == EmbeddedPlusScte20) onEmbeddedPlusScte20();
        else if (this == Imsc) onImsc();
        else if (this == Scte20PlusEmbedded) onScte20PlusEmbedded();
        else if (this == Scc) onScc();
        else if (this == Srt) onSrt();
        else if (this == Smi) onSmi();
        else if (this == Teletext) onTeletext();
        else if (this == Ttml) onTtml();
        else if (this == Webvtt) onWebvtt();
        else otherwise(Value);
    }
}
