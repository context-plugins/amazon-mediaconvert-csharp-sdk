using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the event message box (eMSG) version for ID3 timed metadata in your output. For more information, see ISO/IEC 23009-1:2022 section 5.10.3.3.3 Syntax. Leave blank to use the default value Version 0. When you specify Version 1, you must also set ID3 metadata to Passthrough.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimedMetadataBoxVersion>))]
public sealed class TimedMetadataBoxVersion : OpenStringEnum<TimedMetadataBoxVersion>
{
    private TimedMetadataBoxVersion(string value) : base(value)
    {
    }

    public static readonly TimedMetadataBoxVersion Version0 = new("VERSION_0");

    public static readonly TimedMetadataBoxVersion Version1 = new("VERSION_1");

    public TResult Match<TResult>(Func<TResult> onVersion0,
        Func<TResult> onVersion1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Version0 => onVersion0(),
            _ when this == Version1 => onVersion1(),
            _ => otherwise(Value)
        };

    public void Match(Action onVersion0, Action onVersion1, Action<string> otherwise)
    {
        if (this == Version0) onVersion0();
        else if (this == Version1) onVersion1();
        else otherwise(Value);
    }
}
