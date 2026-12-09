using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PerFrameMetric>))]
public sealed class PerFrameMetric : OpenStringEnum<PerFrameMetric>
{
    private PerFrameMetric(string value) : base(value)
    {
    }

    public static readonly PerFrameMetric Psnr = new("PSNR");

    public static readonly PerFrameMetric Ssim = new("SSIM");

    public static readonly PerFrameMetric MsSsim = new("MS_SSIM");

    public static readonly PerFrameMetric PsnrHvs = new("PSNR_HVS");

    public static readonly PerFrameMetric Vmaf = new("VMAF");

    public static readonly PerFrameMetric Qvbr = new("QVBR");

    public static readonly PerFrameMetric ShotChange = new("SHOT_CHANGE");

    public TResult Match<TResult>(Func<TResult> onPsnr,
        Func<TResult> onSsim,
        Func<TResult> onMsSsim,
        Func<TResult> onPsnrHvs,
        Func<TResult> onVmaf,
        Func<TResult> onQvbr,
        Func<TResult> onShotChange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Psnr => onPsnr(),
            _ when this == Ssim => onSsim(),
            _ when this == MsSsim => onMsSsim(),
            _ when this == PsnrHvs => onPsnrHvs(),
            _ when this == Vmaf => onVmaf(),
            _ when this == Qvbr => onQvbr(),
            _ when this == ShotChange => onShotChange(),
            _ => otherwise(Value)
        };

    public void Match(Action onPsnr,
        Action onSsim,
        Action onMsSsim,
        Action onPsnrHvs,
        Action onVmaf,
        Action onQvbr,
        Action onShotChange,
        Action<string> otherwise)
    {
        if (this == Psnr) onPsnr();
        else if (this == Ssim) onSsim();
        else if (this == MsSsim) onMsSsim();
        else if (this == PsnrHvs) onPsnrHvs();
        else if (this == Vmaf) onVmaf();
        else if (this == Qvbr) onQvbr();
        else if (this == ShotChange) onShotChange();
        else otherwise(Value);
    }
}
