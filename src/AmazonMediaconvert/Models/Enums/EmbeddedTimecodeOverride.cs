using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set Embedded timecode override to Use MDPM when your AVCHD input contains timecode tag data in the Modified Digital Video Pack Metadata. When you do, we recommend you also set Timecode source to Embedded. Leave Embedded timecode override blank, or set to None, when your input does not contain MDPM timecode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EmbeddedTimecodeOverride>))]
public sealed class EmbeddedTimecodeOverride : OpenStringEnum<EmbeddedTimecodeOverride>
{
    private EmbeddedTimecodeOverride(string value) : base(value)
    {
    }

    public static readonly EmbeddedTimecodeOverride None = new("NONE");

    public static readonly EmbeddedTimecodeOverride UseMdpm = new("USE_MDPM");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onUseMdpm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == UseMdpm => onUseMdpm(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onUseMdpm, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == UseMdpm) onUseMdpm();
        else otherwise(Value);
    }
}
