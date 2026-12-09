using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify an H.264 level that is consistent with your output video settings. If you aren't sure what level to specify, choose Auto.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecLevel>))]
public sealed class CodecLevel : OpenStringEnum<CodecLevel>
{
    private CodecLevel(string value) : base(value)
    {
    }

    public static readonly CodecLevel Auto = new("AUTO");

    public static readonly CodecLevel Level1 = new("LEVEL_1");

    public static readonly CodecLevel Level11 = new("LEVEL_1_1");

    public static readonly CodecLevel Level12 = new("LEVEL_1_2");

    public static readonly CodecLevel Level13 = new("LEVEL_1_3");

    public static readonly CodecLevel Level2 = new("LEVEL_2");

    public static readonly CodecLevel Level21 = new("LEVEL_2_1");

    public static readonly CodecLevel Level22 = new("LEVEL_2_2");

    public static readonly CodecLevel Level3 = new("LEVEL_3");

    public static readonly CodecLevel Level31 = new("LEVEL_3_1");

    public static readonly CodecLevel Level32 = new("LEVEL_3_2");

    public static readonly CodecLevel Level4 = new("LEVEL_4");

    public static readonly CodecLevel Level41 = new("LEVEL_4_1");

    public static readonly CodecLevel Level42 = new("LEVEL_4_2");

    public static readonly CodecLevel Level5 = new("LEVEL_5");

    public static readonly CodecLevel Level51 = new("LEVEL_5_1");

    public static readonly CodecLevel Level52 = new("LEVEL_5_2");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onLevel1,
        Func<TResult> onLevel11,
        Func<TResult> onLevel12,
        Func<TResult> onLevel13,
        Func<TResult> onLevel2,
        Func<TResult> onLevel21,
        Func<TResult> onLevel22,
        Func<TResult> onLevel3,
        Func<TResult> onLevel31,
        Func<TResult> onLevel32,
        Func<TResult> onLevel4,
        Func<TResult> onLevel41,
        Func<TResult> onLevel42,
        Func<TResult> onLevel5,
        Func<TResult> onLevel51,
        Func<TResult> onLevel52,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Level1 => onLevel1(),
            _ when this == Level11 => onLevel11(),
            _ when this == Level12 => onLevel12(),
            _ when this == Level13 => onLevel13(),
            _ when this == Level2 => onLevel2(),
            _ when this == Level21 => onLevel21(),
            _ when this == Level22 => onLevel22(),
            _ when this == Level3 => onLevel3(),
            _ when this == Level31 => onLevel31(),
            _ when this == Level32 => onLevel32(),
            _ when this == Level4 => onLevel4(),
            _ when this == Level41 => onLevel41(),
            _ when this == Level42 => onLevel42(),
            _ when this == Level5 => onLevel5(),
            _ when this == Level51 => onLevel51(),
            _ when this == Level52 => onLevel52(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto,
        Action onLevel1,
        Action onLevel11,
        Action onLevel12,
        Action onLevel13,
        Action onLevel2,
        Action onLevel21,
        Action onLevel22,
        Action onLevel3,
        Action onLevel31,
        Action onLevel32,
        Action onLevel4,
        Action onLevel41,
        Action onLevel42,
        Action onLevel5,
        Action onLevel51,
        Action onLevel52,
        Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Level1) onLevel1();
        else if (this == Level11) onLevel11();
        else if (this == Level12) onLevel12();
        else if (this == Level13) onLevel13();
        else if (this == Level2) onLevel2();
        else if (this == Level21) onLevel21();
        else if (this == Level22) onLevel22();
        else if (this == Level3) onLevel3();
        else if (this == Level31) onLevel31();
        else if (this == Level32) onLevel32();
        else if (this == Level4) onLevel4();
        else if (this == Level41) onLevel41();
        else if (this == Level42) onLevel42();
        else if (this == Level5) onLevel5();
        else if (this == Level51) onLevel51();
        else if (this == Level52) onLevel52();
        else otherwise(Value);
    }
}
