using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Specify how often MediaConvert sends STATUS_UPDATE events to Amazon CloudWatch Events. Set the interval, in seconds, between status updates. MediaConvert sends an update at this interval from the time the service begins processing your job to the time it completes the transcode or encounters an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateIntervalJobs2017829Request>))]
public sealed class StatusUpdateIntervalJobs2017829Request : OpenStringEnum<StatusUpdateIntervalJobs2017829Request>
{
    private StatusUpdateIntervalJobs2017829Request(string value) : base(value)
    {
    }

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds10 = new("SECONDS_10");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds12 = new("SECONDS_12");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds15 = new("SECONDS_15");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds20 = new("SECONDS_20");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds30 = new("SECONDS_30");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds60 = new("SECONDS_60");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds120 = new("SECONDS_120");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds180 = new("SECONDS_180");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds240 = new("SECONDS_240");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds300 = new("SECONDS_300");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds360 = new("SECONDS_360");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds420 = new("SECONDS_420");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds480 = new("SECONDS_480");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds540 = new("SECONDS_540");

    public static readonly StatusUpdateIntervalJobs2017829Request Seconds600 = new("SECONDS_600");

    public TResult Match<TResult>(Func<TResult> onSeconds10,
        Func<TResult> onSeconds12,
        Func<TResult> onSeconds15,
        Func<TResult> onSeconds20,
        Func<TResult> onSeconds30,
        Func<TResult> onSeconds60,
        Func<TResult> onSeconds120,
        Func<TResult> onSeconds180,
        Func<TResult> onSeconds240,
        Func<TResult> onSeconds300,
        Func<TResult> onSeconds360,
        Func<TResult> onSeconds420,
        Func<TResult> onSeconds480,
        Func<TResult> onSeconds540,
        Func<TResult> onSeconds600,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds10 => onSeconds10(),
            _ when this == Seconds12 => onSeconds12(),
            _ when this == Seconds15 => onSeconds15(),
            _ when this == Seconds20 => onSeconds20(),
            _ when this == Seconds30 => onSeconds30(),
            _ when this == Seconds60 => onSeconds60(),
            _ when this == Seconds120 => onSeconds120(),
            _ when this == Seconds180 => onSeconds180(),
            _ when this == Seconds240 => onSeconds240(),
            _ when this == Seconds300 => onSeconds300(),
            _ when this == Seconds360 => onSeconds360(),
            _ when this == Seconds420 => onSeconds420(),
            _ when this == Seconds480 => onSeconds480(),
            _ when this == Seconds540 => onSeconds540(),
            _ when this == Seconds600 => onSeconds600(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds10,
        Action onSeconds12,
        Action onSeconds15,
        Action onSeconds20,
        Action onSeconds30,
        Action onSeconds60,
        Action onSeconds120,
        Action onSeconds180,
        Action onSeconds240,
        Action onSeconds300,
        Action onSeconds360,
        Action onSeconds420,
        Action onSeconds480,
        Action onSeconds540,
        Action onSeconds600,
        Action<string> otherwise)
    {
        if (this == Seconds10) onSeconds10();
        else if (this == Seconds12) onSeconds12();
        else if (this == Seconds15) onSeconds15();
        else if (this == Seconds20) onSeconds20();
        else if (this == Seconds30) onSeconds30();
        else if (this == Seconds60) onSeconds60();
        else if (this == Seconds120) onSeconds120();
        else if (this == Seconds180) onSeconds180();
        else if (this == Seconds240) onSeconds240();
        else if (this == Seconds300) onSeconds300();
        else if (this == Seconds360) onSeconds360();
        else if (this == Seconds420) onSeconds420();
        else if (this == Seconds480) onSeconds480();
        else if (this == Seconds540) onSeconds540();
        else if (this == Seconds600) onSeconds600();
        else otherwise(Value);
    }
}
