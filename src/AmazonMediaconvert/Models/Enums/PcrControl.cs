using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to PCR_EVERY_PES_PACKET, a Program Clock Reference value is inserted for every Packetized Elementary Stream (PES) header. This is effective only when the PCR PID is the same as the video or audio elementary stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PcrControl>))]
public sealed class PcrControl : OpenStringEnum<PcrControl>
{
    private PcrControl(string value) : base(value)
    {
    }

    public static readonly PcrControl PcrEveryPesPacket = new("PCR_EVERY_PES_PACKET");

    public static readonly PcrControl ConfiguredPcrPeriod = new("CONFIGURED_PCR_PERIOD");

    public TResult Match<TResult>(Func<TResult> onPcrEveryPesPacket,
        Func<TResult> onConfiguredPcrPeriod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PcrEveryPesPacket => onPcrEveryPesPacket(),
            _ when this == ConfiguredPcrPeriod => onConfiguredPcrPeriod(),
            _ => otherwise(Value)
        };

    public void Match(Action onPcrEveryPesPacket, Action onConfiguredPcrPeriod, Action<string> otherwise)
    {
        if (this == PcrEveryPesPacket) onPcrEveryPesPacket();
        else if (this == ConfiguredPcrPeriod) onConfiguredPcrPeriod();
        else otherwise(Value);
    }
}
