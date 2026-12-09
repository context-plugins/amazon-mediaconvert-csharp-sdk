using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Applies only to 608 Embedded output captions. Insert: Include CLOSED-CAPTIONS lines in the manifest. Specify at least one language in the CC1 Language Code field. One CLOSED-CAPTION line is added for each Language Code you specify. Make sure to specify the languages in the order in which they appear in the original source (if the source is embedded format) or the order of the caption selectors (if the source is other than embedded). Otherwise, languages in the manifest will not match up properly with the output captions. None: Include CLOSED-CAPTIONS=NONE line in the manifest. Omit: Omit any C
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaptionLanguageSetting>))]
public sealed class CaptionLanguageSetting : OpenStringEnum<CaptionLanguageSetting>
{
    private CaptionLanguageSetting(string value) : base(value)
    {
    }

    public static readonly CaptionLanguageSetting Insert = new("INSERT");

    public static readonly CaptionLanguageSetting Omit = new("OMIT");

    public static readonly CaptionLanguageSetting None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onInsert,
        Func<TResult> onOmit,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insert => onInsert(),
            _ when this == Omit => onOmit(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsert, Action onOmit, Action onNone, Action<string> otherwise)
    {
        if (this == Insert) onInsert();
        else if (this == Omit) onOmit();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
