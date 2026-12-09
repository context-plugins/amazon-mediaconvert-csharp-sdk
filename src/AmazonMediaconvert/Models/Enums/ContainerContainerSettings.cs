using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Container for this output. Some containers require a container settings object. If not specified, the default object will be created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContainerContainerSettings>))]
public sealed class ContainerContainerSettings : OpenStringEnum<ContainerContainerSettings>
{
    private ContainerContainerSettings(string value) : base(value)
    {
    }

    public static readonly ContainerContainerSettings F4V = new("F4V");

    public static readonly ContainerContainerSettings Gif = new("GIF");

    public static readonly ContainerContainerSettings Ismv = new("ISMV");

    public static readonly ContainerContainerSettings M2Ts = new("M2TS");

    public static readonly ContainerContainerSettings M3U8 = new("M3U8");

    public static readonly ContainerContainerSettings Cmfc = new("CMFC");

    public static readonly ContainerContainerSettings Mov = new("MOV");

    public static readonly ContainerContainerSettings Mp4 = new("MP4");

    public static readonly ContainerContainerSettings Mpd = new("MPD");

    public static readonly ContainerContainerSettings Mxf = new("MXF");

    public static readonly ContainerContainerSettings Ogg = new("OGG");

    public static readonly ContainerContainerSettings Webm = new("WEBM");

    public static readonly ContainerContainerSettings Raw = new("RAW");

    public static readonly ContainerContainerSettings Y4M = new("Y4M");

    public TResult Match<TResult>(Func<TResult> onF4V,
        Func<TResult> onGif,
        Func<TResult> onIsmv,
        Func<TResult> onM2Ts,
        Func<TResult> onM3U8,
        Func<TResult> onCmfc,
        Func<TResult> onMov,
        Func<TResult> onMp4,
        Func<TResult> onMpd,
        Func<TResult> onMxf,
        Func<TResult> onOgg,
        Func<TResult> onWebm,
        Func<TResult> onRaw,
        Func<TResult> onY4M,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == F4V => onF4V(),
            _ when this == Gif => onGif(),
            _ when this == Ismv => onIsmv(),
            _ when this == M2Ts => onM2Ts(),
            _ when this == M3U8 => onM3U8(),
            _ when this == Cmfc => onCmfc(),
            _ when this == Mov => onMov(),
            _ when this == Mp4 => onMp4(),
            _ when this == Mpd => onMpd(),
            _ when this == Mxf => onMxf(),
            _ when this == Ogg => onOgg(),
            _ when this == Webm => onWebm(),
            _ when this == Raw => onRaw(),
            _ when this == Y4M => onY4M(),
            _ => otherwise(Value)
        };

    public void Match(Action onF4V,
        Action onGif,
        Action onIsmv,
        Action onM2Ts,
        Action onM3U8,
        Action onCmfc,
        Action onMov,
        Action onMp4,
        Action onMpd,
        Action onMxf,
        Action onOgg,
        Action onWebm,
        Action onRaw,
        Action onY4M,
        Action<string> otherwise)
    {
        if (this == F4V) onF4V();
        else if (this == Gif) onGif();
        else if (this == Ismv) onIsmv();
        else if (this == M2Ts) onM2Ts();
        else if (this == M3U8) onM3U8();
        else if (this == Cmfc) onCmfc();
        else if (this == Mov) onMov();
        else if (this == Mp4) onMp4();
        else if (this == Mpd) onMpd();
        else if (this == Mxf) onMxf();
        else if (this == Ogg) onOgg();
        else if (this == Webm) onWebm();
        else if (this == Raw) onRaw();
        else if (this == Y4M) onY4M();
        else otherwise(Value);
    }
}
