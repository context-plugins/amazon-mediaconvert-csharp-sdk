using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// H.265 Level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecLevelH265Settings>))]
public sealed class CodecLevelH265Settings : OpenStringEnum<CodecLevelH265Settings>
{
    private CodecLevelH265Settings(string value) : base(value)
    {
    }

    public static readonly CodecLevelH265Settings Auto = new("AUTO");

    public static readonly CodecLevelH265Settings Level1 = new("LEVEL_1");

    public static readonly CodecLevelH265Settings Level2 = new("LEVEL_2");

    public static readonly CodecLevelH265Settings Level21 = new("LEVEL_2_1");

    public static readonly CodecLevelH265Settings Level3 = new("LEVEL_3");

    public static readonly CodecLevelH265Settings Level31 = new("LEVEL_3_1");

    public static readonly CodecLevelH265Settings Level4 = new("LEVEL_4");

    public static readonly CodecLevelH265Settings Level41 = new("LEVEL_4_1");

    public static readonly CodecLevelH265Settings Level5 = new("LEVEL_5");

    public static readonly CodecLevelH265Settings Level51 = new("LEVEL_5_1");

    public static readonly CodecLevelH265Settings Level52 = new("LEVEL_5_2");

    public static readonly CodecLevelH265Settings Level6 = new("LEVEL_6");

    public static readonly CodecLevelH265Settings Level61 = new("LEVEL_6_1");

    public static readonly CodecLevelH265Settings Level62 = new("LEVEL_6_2");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onLevel1,
        Func<TResult> onLevel2,
        Func<TResult> onLevel21,
        Func<TResult> onLevel3,
        Func<TResult> onLevel31,
        Func<TResult> onLevel4,
        Func<TResult> onLevel41,
        Func<TResult> onLevel5,
        Func<TResult> onLevel51,
        Func<TResult> onLevel52,
        Func<TResult> onLevel6,
        Func<TResult> onLevel61,
        Func<TResult> onLevel62,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Level1 => onLevel1(),
            _ when this == Level2 => onLevel2(),
            _ when this == Level21 => onLevel21(),
            _ when this == Level3 => onLevel3(),
            _ when this == Level31 => onLevel31(),
            _ when this == Level4 => onLevel4(),
            _ when this == Level41 => onLevel41(),
            _ when this == Level5 => onLevel5(),
            _ when this == Level51 => onLevel51(),
            _ when this == Level52 => onLevel52(),
            _ when this == Level6 => onLevel6(),
            _ when this == Level61 => onLevel61(),
            _ when this == Level62 => onLevel62(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto,
        Action onLevel1,
        Action onLevel2,
        Action onLevel21,
        Action onLevel3,
        Action onLevel31,
        Action onLevel4,
        Action onLevel41,
        Action onLevel5,
        Action onLevel51,
        Action onLevel52,
        Action onLevel6,
        Action onLevel61,
        Action onLevel62,
        Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Level1) onLevel1();
        else if (this == Level2) onLevel2();
        else if (this == Level21) onLevel21();
        else if (this == Level3) onLevel3();
        else if (this == Level31) onLevel31();
        else if (this == Level4) onLevel4();
        else if (this == Level41) onLevel41();
        else if (this == Level5) onLevel5();
        else if (this == Level51) onLevel51();
        else if (this == Level52) onLevel52();
        else if (this == Level6) onLevel6();
        else if (this == Level61) onLevel61();
        else if (this == Level62) onLevel62();
        else otherwise(Value);
    }
}
