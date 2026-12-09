using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// This setting applies only to ProRes 4444 and ProRes 4444 XQ outputs that you create from inputs that use 4:4:4 chroma sampling. Set Preserve 4:4:4 sampling to allow outputs to also use 4:4:4 chroma sampling. You must specify a value for this setting when your output codec profile supports 4:4:4 chroma sampling. Related Settings: For Apple ProRes outputs with 4:4:4 chroma sampling: Choose Preserve 4:4:4 sampling. Use when your input has 4:4:4 chroma sampling and your output codec Profile is Apple ProRes 4444 or 4444 XQ. Note that when you choose Preserve 4:4:4 sampling, you cannot include any o
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChromaSampling>))]
public sealed class ChromaSampling : OpenStringEnum<ChromaSampling>
{
    private ChromaSampling(string value) : base(value)
    {
    }

    public static readonly ChromaSampling Preserve444Sampling = new("PRESERVE_444_SAMPLING");

    public static readonly ChromaSampling SubsampleTo422 = new("SUBSAMPLE_TO_422");

    public TResult Match<TResult>(Func<TResult> onPreserve444Sampling,
        Func<TResult> onSubsampleTo422,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preserve444Sampling => onPreserve444Sampling(),
            _ when this == SubsampleTo422 => onSubsampleTo422(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreserve444Sampling, Action onSubsampleTo422, Action<string> otherwise)
    {
        if (this == Preserve444Sampling) onPreserve444Sampling();
        else if (this == SubsampleTo422) onSubsampleTo422();
        else otherwise(Value);
    }
}
