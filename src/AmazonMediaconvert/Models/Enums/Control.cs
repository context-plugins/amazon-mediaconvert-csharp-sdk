using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description>When set to NORMAL (default), the deinterlacer does not convert frames that are tagged in metadata as progressive. It will only convert those that are tagged as some other type. - When set to FORCE_ALL_FRAMES, the deinterlacer converts every frame to progressive - even those that are already tagged as progressive. Turn Force mode on only if there is a good chance that the metadata has tagged frames as progressive when they are not progressive. Do not turn on otherwise; processing frames that are already progressive into progressive will probably result in lower quality video.</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Control>))]
public sealed class Control : OpenStringEnum<Control>
{
    private Control(string value) : base(value)
    {
    }

    public static readonly Control ForceAllFrames = new("FORCE_ALL_FRAMES");

    public static readonly Control Normal = new("NORMAL");

    public TResult Match<TResult>(Func<TResult> onForceAllFrames,
        Func<TResult> onNormal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ForceAllFrames => onForceAllFrames(),
            _ when this == Normal => onNormal(),
            _ => otherwise(Value)
        };

    public void Match(Action onForceAllFrames, Action onNormal, Action<string> otherwise)
    {
        if (this == ForceAllFrames) onForceAllFrames();
        else if (this == Normal) onNormal();
        else otherwise(Value);
    }
}
