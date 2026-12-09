using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting only when you specify SCTE-35 markers from ESAM. Choose INSERT to put SCTE-35 markers in this output at the insertion points that you specify in an ESAM XML document. Provide the document in the setting SCC XML.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scte35Esam>))]
public sealed class Scte35Esam : OpenStringEnum<Scte35Esam>
{
    private Scte35Esam(string value) : base(value)
    {
    }

    public static readonly Scte35Esam Insert = new("INSERT");

    public static readonly Scte35Esam None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onInsert, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insert => onInsert(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsert, Action onNone, Action<string> otherwise)
    {
        if (this == Insert) onInsert();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
