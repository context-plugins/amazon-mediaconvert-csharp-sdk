using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting only when your audio codec is a Dolby one (AC3, EAC3, or Atmos) and your downstream workflow requires that your DASH manifest use the Dolby channel configuration tag, rather than the MPEG one. For example, you might need to use this to make dynamic ad insertion work. Specify which audio channel configuration scheme ID URI MediaConvert writes in your DASH manifest. Keep the default value, MPEG channel configuration, to have MediaConvert write this: urn:mpeg:mpegB:cicp:ChannelConfiguration. Choose Dolby channel configuration to have MediaConvert write this instead: tag:dolby.com
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioChannelConfigSchemeIdUri>))]
public sealed class AudioChannelConfigSchemeIdUri : OpenStringEnum<AudioChannelConfigSchemeIdUri>
{
    private AudioChannelConfigSchemeIdUri(string value) : base(value)
    {
    }

    public static readonly AudioChannelConfigSchemeIdUri MpegChannelConfiguration = new("MPEG_CHANNEL_CONFIGURATION");

    public static readonly AudioChannelConfigSchemeIdUri DolbyChannelConfiguration = new("DOLBY_CHANNEL_CONFIGURATION");

    public TResult Match<TResult>(Func<TResult> onMpegChannelConfiguration,
        Func<TResult> onDolbyChannelConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MpegChannelConfiguration => onMpegChannelConfiguration(),
            _ when this == DolbyChannelConfiguration => onDolbyChannelConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onMpegChannelConfiguration, Action onDolbyChannelConfiguration, Action<string> otherwise)
    {
        if (this == MpegChannelConfiguration) onMpegChannelConfiguration();
        else if (this == DolbyChannelConfiguration) onDolbyChannelConfiguration();
        else otherwise(Value);
    }
}
