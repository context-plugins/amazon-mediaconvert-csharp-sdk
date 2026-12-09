using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ChannelTagAudioChannelTaggingSettings>))]
public sealed class ChannelTagAudioChannelTaggingSettings : OpenStringEnum<ChannelTagAudioChannelTaggingSettings>
{
    private ChannelTagAudioChannelTaggingSettings(string value) : base(value)
    {
    }

    public static readonly ChannelTagAudioChannelTaggingSettings L = new("L");

    public static readonly ChannelTagAudioChannelTaggingSettings R = new("R");

    public static readonly ChannelTagAudioChannelTaggingSettings C = new("C");

    public static readonly ChannelTagAudioChannelTaggingSettings Lfe = new("LFE");

    public static readonly ChannelTagAudioChannelTaggingSettings Ls = new("LS");

    public static readonly ChannelTagAudioChannelTaggingSettings Rs = new("RS");

    public static readonly ChannelTagAudioChannelTaggingSettings Lc = new("LC");

    public static readonly ChannelTagAudioChannelTaggingSettings Rc = new("RC");

    public static readonly ChannelTagAudioChannelTaggingSettings Cs = new("CS");

    public static readonly ChannelTagAudioChannelTaggingSettings Lsd = new("LSD");

    public static readonly ChannelTagAudioChannelTaggingSettings Rsd = new("RSD");

    public static readonly ChannelTagAudioChannelTaggingSettings Tcs = new("TCS");

    public static readonly ChannelTagAudioChannelTaggingSettings Vhl = new("VHL");

    public static readonly ChannelTagAudioChannelTaggingSettings Vhc = new("VHC");

    public static readonly ChannelTagAudioChannelTaggingSettings Vhr = new("VHR");

    public static readonly ChannelTagAudioChannelTaggingSettings Tbl = new("TBL");

    public static readonly ChannelTagAudioChannelTaggingSettings Tbc = new("TBC");

    public static readonly ChannelTagAudioChannelTaggingSettings Tbr = new("TBR");

    public static readonly ChannelTagAudioChannelTaggingSettings Rsl = new("RSL");

    public static readonly ChannelTagAudioChannelTaggingSettings Rsr = new("RSR");

    public static readonly ChannelTagAudioChannelTaggingSettings Lw = new("LW");

    public static readonly ChannelTagAudioChannelTaggingSettings Rw = new("RW");

    public static readonly ChannelTagAudioChannelTaggingSettings Lfe2 = new("LFE2");

    public static readonly ChannelTagAudioChannelTaggingSettings Lt = new("LT");

    public static readonly ChannelTagAudioChannelTaggingSettings Rt = new("RT");

    public static readonly ChannelTagAudioChannelTaggingSettings Hi = new("HI");

    public static readonly ChannelTagAudioChannelTaggingSettings Nar = new("NAR");

    public static readonly ChannelTagAudioChannelTaggingSettings M = new("M");

    public TResult Match<TResult>(Func<TResult> onL,
        Func<TResult> onR,
        Func<TResult> onC,
        Func<TResult> onLfe,
        Func<TResult> onLs,
        Func<TResult> onRs,
        Func<TResult> onLc,
        Func<TResult> onRc,
        Func<TResult> onCs,
        Func<TResult> onLsd,
        Func<TResult> onRsd,
        Func<TResult> onTcs,
        Func<TResult> onVhl,
        Func<TResult> onVhc,
        Func<TResult> onVhr,
        Func<TResult> onTbl,
        Func<TResult> onTbc,
        Func<TResult> onTbr,
        Func<TResult> onRsl,
        Func<TResult> onRsr,
        Func<TResult> onLw,
        Func<TResult> onRw,
        Func<TResult> onLfe2,
        Func<TResult> onLt,
        Func<TResult> onRt,
        Func<TResult> onHi,
        Func<TResult> onNar,
        Func<TResult> onM,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == L => onL(),
            _ when this == R => onR(),
            _ when this == C => onC(),
            _ when this == Lfe => onLfe(),
            _ when this == Ls => onLs(),
            _ when this == Rs => onRs(),
            _ when this == Lc => onLc(),
            _ when this == Rc => onRc(),
            _ when this == Cs => onCs(),
            _ when this == Lsd => onLsd(),
            _ when this == Rsd => onRsd(),
            _ when this == Tcs => onTcs(),
            _ when this == Vhl => onVhl(),
            _ when this == Vhc => onVhc(),
            _ when this == Vhr => onVhr(),
            _ when this == Tbl => onTbl(),
            _ when this == Tbc => onTbc(),
            _ when this == Tbr => onTbr(),
            _ when this == Rsl => onRsl(),
            _ when this == Rsr => onRsr(),
            _ when this == Lw => onLw(),
            _ when this == Rw => onRw(),
            _ when this == Lfe2 => onLfe2(),
            _ when this == Lt => onLt(),
            _ when this == Rt => onRt(),
            _ when this == Hi => onHi(),
            _ when this == Nar => onNar(),
            _ when this == M => onM(),
            _ => otherwise(Value)
        };

    public void Match(Action onL,
        Action onR,
        Action onC,
        Action onLfe,
        Action onLs,
        Action onRs,
        Action onLc,
        Action onRc,
        Action onCs,
        Action onLsd,
        Action onRsd,
        Action onTcs,
        Action onVhl,
        Action onVhc,
        Action onVhr,
        Action onTbl,
        Action onTbc,
        Action onTbr,
        Action onRsl,
        Action onRsr,
        Action onLw,
        Action onRw,
        Action onLfe2,
        Action onLt,
        Action onRt,
        Action onHi,
        Action onNar,
        Action onM,
        Action<string> otherwise)
    {
        if (this == L) onL();
        else if (this == R) onR();
        else if (this == C) onC();
        else if (this == Lfe) onLfe();
        else if (this == Ls) onLs();
        else if (this == Rs) onRs();
        else if (this == Lc) onLc();
        else if (this == Rc) onRc();
        else if (this == Cs) onCs();
        else if (this == Lsd) onLsd();
        else if (this == Rsd) onRsd();
        else if (this == Tcs) onTcs();
        else if (this == Vhl) onVhl();
        else if (this == Vhc) onVhc();
        else if (this == Vhr) onVhr();
        else if (this == Tbl) onTbl();
        else if (this == Tbc) onTbc();
        else if (this == Tbr) onTbr();
        else if (this == Rsl) onRsl();
        else if (this == Rsr) onRsr();
        else if (this == Lw) onLw();
        else if (this == Rw) onRw();
        else if (this == Lfe2) onLfe2();
        else if (this == Lt) onLt();
        else if (this == Rt) onRt();
        else if (this == Hi) onHi();
        else if (this == Nar) onNar();
        else if (this == M) onM();
        else otherwise(Value);
    }
}
