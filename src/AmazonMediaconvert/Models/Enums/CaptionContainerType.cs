using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting only in DASH output groups that include sidecar TTML, IMSC or WEBVTT captions. You specify sidecar captions in a separate output from your audio and video. Choose Raw for captions in a single XML file in a raw container. Choose Fragmented MPEG-4 for captions in XML format contained within fragmented MP4 files. This set of fragmented MP4 files is separate from your video and audio fragmented MP4 files.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaptionContainerType>))]
public sealed class CaptionContainerType : OpenStringEnum<CaptionContainerType>
{
    private CaptionContainerType(string value) : base(value)
    {
    }

    public static readonly CaptionContainerType Raw = new("RAW");

    public static readonly CaptionContainerType FragmentedMp4 = new("FRAGMENTED_MP4");

    public TResult Match<TResult>(Func<TResult> onRaw,
        Func<TResult> onFragmentedMp4,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Raw => onRaw(),
            _ when this == FragmentedMp4 => onFragmentedMp4(),
            _ => otherwise(Value)
        };

    public void Match(Action onRaw, Action onFragmentedMp4, Action<string> otherwise)
    {
        if (this == Raw) onRaw();
        else if (this == FragmentedMp4) onFragmentedMp4();
        else otherwise(Value);
    }
}
