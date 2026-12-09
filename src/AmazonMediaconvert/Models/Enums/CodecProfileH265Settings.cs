using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Represents the Profile and Tier, per the HEVC (H.265) specification. Selections are grouped as [Profile] / [Tier], so "Main/High" represents Main Profile with High Tier. 4:2:2 profiles are only available with the HEVC 4:2:2 License.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecProfileH265Settings>))]
public sealed class CodecProfileH265Settings : OpenStringEnum<CodecProfileH265Settings>
{
    private CodecProfileH265Settings(string value) : base(value)
    {
    }

    public static readonly CodecProfileH265Settings MainMain = new("MAIN_MAIN");

    public static readonly CodecProfileH265Settings MainHigh = new("MAIN_HIGH");

    public static readonly CodecProfileH265Settings Main10Main = new("MAIN10_MAIN");

    public static readonly CodecProfileH265Settings Main10High = new("MAIN10_HIGH");

    public static readonly CodecProfileH265Settings Main4228BitMain = new("MAIN_422_8BIT_MAIN");

    public static readonly CodecProfileH265Settings Main4228BitHigh = new("MAIN_422_8BIT_HIGH");

    public static readonly CodecProfileH265Settings Main42210BitMain = new("MAIN_422_10BIT_MAIN");

    public static readonly CodecProfileH265Settings Main42210BitHigh = new("MAIN_422_10BIT_HIGH");

    public TResult Match<TResult>(Func<TResult> onMainMain,
        Func<TResult> onMainHigh,
        Func<TResult> onMain10Main,
        Func<TResult> onMain10High,
        Func<TResult> onMain4228BitMain,
        Func<TResult> onMain4228BitHigh,
        Func<TResult> onMain42210BitMain,
        Func<TResult> onMain42210BitHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MainMain => onMainMain(),
            _ when this == MainHigh => onMainHigh(),
            _ when this == Main10Main => onMain10Main(),
            _ when this == Main10High => onMain10High(),
            _ when this == Main4228BitMain => onMain4228BitMain(),
            _ when this == Main4228BitHigh => onMain4228BitHigh(),
            _ when this == Main42210BitMain => onMain42210BitMain(),
            _ when this == Main42210BitHigh => onMain42210BitHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onMainMain,
        Action onMainHigh,
        Action onMain10Main,
        Action onMain10High,
        Action onMain4228BitMain,
        Action onMain4228BitHigh,
        Action onMain42210BitMain,
        Action onMain42210BitHigh,
        Action<string> otherwise)
    {
        if (this == MainMain) onMainMain();
        else if (this == MainHigh) onMainHigh();
        else if (this == Main10Main) onMain10Main();
        else if (this == Main10High) onMain10High();
        else if (this == Main4228BitMain) onMain4228BitMain();
        else if (this == Main4228BitHigh) onMain4228BitHigh();
        else if (this == Main42210BitMain) onMain42210BitMain();
        else if (this == Main42210BitHigh) onMain42210BitHigh();
        else otherwise(Value);
    }
}
