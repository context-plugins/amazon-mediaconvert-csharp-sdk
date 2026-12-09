using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the VC3 class to choose the quality characteristics for this output. VC3 class, together with the settings Framerate (framerateNumerator and framerateDenominator) and Resolution (height and width), determine your output bitrate. For example, say that your video resolution is 1920x1080 and your framerate is 29.97. Then Class 145 gives you an output with a bitrate of approximately 145 Mbps and Class 220 gives you and output with a bitrate of approximately 220 Mbps. VC3 class also specifies the color bit depth of your output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Vc3Class>))]
public sealed class Vc3Class : OpenStringEnum<Vc3Class>
{
    private Vc3Class(string value) : base(value)
    {
    }

    public static readonly Vc3Class Class1458Bit = new("CLASS_145_8BIT");

    public static readonly Vc3Class Class2208Bit = new("CLASS_220_8BIT");

    public static readonly Vc3Class Class22010Bit = new("CLASS_220_10BIT");

    public TResult Match<TResult>(Func<TResult> onClass1458Bit,
        Func<TResult> onClass2208Bit,
        Func<TResult> onClass22010Bit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Class1458Bit => onClass1458Bit(),
            _ when this == Class2208Bit => onClass2208Bit(),
            _ when this == Class22010Bit => onClass22010Bit(),
            _ => otherwise(Value)
        };

    public void Match(Action onClass1458Bit, Action onClass2208Bit, Action onClass22010Bit, Action<string> otherwise)
    {
        if (this == Class1458Bit) onClass1458Bit();
        else if (this == Class2208Bit) onClass2208Bit();
        else if (this == Class22010Bit) onClass22010Bit();
        else otherwise(Value);
    }
}
