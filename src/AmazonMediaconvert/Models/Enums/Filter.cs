using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Noise reducer filter to select one of the following spatial image filtering functions. To use this setting, you must also enable Noise reducer. * Bilateral preserves edges while reducing noise. * Mean (softest), Gaussian, Lanczos, and Sharpen (sharpest) do convolution filtering. * Conserve does min/max noise reduction. * Spatial does frequency-domain filtering based on JND principles. * Temporal optimizes video quality for complex motion. * Perceptual exploits perceptual masking, avoiding encoding bits spent on imperceptible detail. * None disables noise reduction, including the perceptual
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Filter>))]
public sealed class Filter : OpenStringEnum<Filter>
{
    private Filter(string value) : base(value)
    {
    }

    public static readonly Filter Bilateral = new("BILATERAL");

    public static readonly Filter Mean = new("MEAN");

    public static readonly Filter Gaussian = new("GAUSSIAN");

    public static readonly Filter Lanczos = new("LANCZOS");

    public static readonly Filter Sharpen = new("SHARPEN");

    public static readonly Filter Conserve = new("CONSERVE");

    public static readonly Filter Spatial = new("SPATIAL");

    public static readonly Filter Temporal = new("TEMPORAL");

    public static readonly Filter Perceptual = new("PERCEPTUAL");

    public static readonly Filter None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBilateral,
        Func<TResult> onMean,
        Func<TResult> onGaussian,
        Func<TResult> onLanczos,
        Func<TResult> onSharpen,
        Func<TResult> onConserve,
        Func<TResult> onSpatial,
        Func<TResult> onTemporal,
        Func<TResult> onPerceptual,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bilateral => onBilateral(),
            _ when this == Mean => onMean(),
            _ when this == Gaussian => onGaussian(),
            _ when this == Lanczos => onLanczos(),
            _ when this == Sharpen => onSharpen(),
            _ when this == Conserve => onConserve(),
            _ when this == Spatial => onSpatial(),
            _ when this == Temporal => onTemporal(),
            _ when this == Perceptual => onPerceptual(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBilateral,
        Action onMean,
        Action onGaussian,
        Action onLanczos,
        Action onSharpen,
        Action onConserve,
        Action onSpatial,
        Action onTemporal,
        Action onPerceptual,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == Bilateral) onBilateral();
        else if (this == Mean) onMean();
        else if (this == Gaussian) onGaussian();
        else if (this == Lanczos) onLanczos();
        else if (this == Sharpen) onSharpen();
        else if (this == Conserve) onConserve();
        else if (this == Spatial) onSpatial();
        else if (this == Temporal) onTemporal();
        else if (this == Perceptual) onPerceptual();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
