using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the type of Nielsen watermarks that you want in your outputs. When you choose NAES 2 and NW, you must provide a value for the setting SID. When you choose CBET, you must provide a value for the setting CSID. When you choose NAES 2, NW, and CBET, you must provide values for both of these settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActiveWatermarkProcess>))]
public sealed class ActiveWatermarkProcess : OpenStringEnum<ActiveWatermarkProcess>
{
    private ActiveWatermarkProcess(string value) : base(value)
    {
    }

    public static readonly ActiveWatermarkProcess Naes2AndNw = new("NAES2_AND_NW");

    public static readonly ActiveWatermarkProcess Cbet = new("CBET");

    public static readonly ActiveWatermarkProcess Naes2AndNwAndCbet = new("NAES2_AND_NW_AND_CBET");

    public TResult Match<TResult>(Func<TResult> onNaes2AndNw,
        Func<TResult> onCbet,
        Func<TResult> onNaes2AndNwAndCbet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Naes2AndNw => onNaes2AndNw(),
            _ when this == Cbet => onCbet(),
            _ when this == Naes2AndNwAndCbet => onNaes2AndNwAndCbet(),
            _ => otherwise(Value)
        };

    public void Match(Action onNaes2AndNw, Action onCbet, Action onNaes2AndNwAndCbet, Action<string> otherwise)
    {
        if (this == Naes2AndNw) onNaes2AndNw();
        else if (this == Cbet) onCbet();
        else if (this == Naes2AndNwAndCbet) onNaes2AndNwAndCbet();
        else otherwise(Value);
    }
}
