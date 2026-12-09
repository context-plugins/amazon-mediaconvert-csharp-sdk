using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If INSERT, Nielsen inaudible tones for media tracking will be detected in the input audio and an equivalent ID3 tag will be inserted in the output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NielsenId3>))]
public sealed class NielsenId3 : OpenStringEnum<NielsenId3>
{
    private NielsenId3(string value) : base(value)
    {
    }

    public static readonly NielsenId3 Insert = new("INSERT");

    public static readonly NielsenId3 None = new("NONE");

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
