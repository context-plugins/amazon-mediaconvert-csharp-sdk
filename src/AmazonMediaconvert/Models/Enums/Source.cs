using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the source of the captions for this caption description. Choose Captions input source (INPUT_CAPTION_SELECTOR) to use a caption selector from your input. Choose Smart subtitling (SMART_SUBTITLE) to have MediaConvert and Elemental Inference generate subtitles automatically from an audio source that you specify.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source InputCaptionSelector = new("INPUT_CAPTION_SELECTOR");

    public static readonly Source SmartSubtitle = new("SMART_SUBTITLE");

    public TResult Match<TResult>(Func<TResult> onInputCaptionSelector,
        Func<TResult> onSmartSubtitle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InputCaptionSelector => onInputCaptionSelector(),
            _ when this == SmartSubtitle => onSmartSubtitle(),
            _ => otherwise(Value)
        };

    public void Match(Action onInputCaptionSelector, Action onSmartSubtitle, Action<string> otherwise)
    {
        if (this == InputCaptionSelector) onInputCaptionSelector();
        else if (this == SmartSubtitle) onSmartSubtitle();
        else otherwise(Value);
    }
}
