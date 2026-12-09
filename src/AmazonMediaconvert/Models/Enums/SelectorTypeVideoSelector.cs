using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the video selector type for your HLS input. Use to specify which video rendition MediaConvert uses from your HLS input. To have MediaConvert automatically use the highest bitrate rendition from your HLS input: Keep the default value, Auto. To manually specify a rendition: Choose Stream. Then enter the unique stream number in the Streams array, starting at 1, corresponding to the stream order in the manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectorTypeVideoSelector>))]
public sealed class SelectorTypeVideoSelector : OpenStringEnum<SelectorTypeVideoSelector>
{
    private SelectorTypeVideoSelector(string value) : base(value)
    {
    }

    public static readonly SelectorTypeVideoSelector Auto = new("AUTO");

    public static readonly SelectorTypeVideoSelector Stream = new("STREAM");

    public TResult Match<TResult>(Func<TResult> onAuto, Func<TResult> onStream, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Stream => onStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onStream, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Stream) onStream();
        else otherwise(Value);
    }
}
