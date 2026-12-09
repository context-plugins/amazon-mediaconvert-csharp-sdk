using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// By default, the service terminates any unterminated captions at the end of each input. If you want the caption to continue onto your next input, disable this setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TerminateCaptions>))]
public sealed class TerminateCaptions : OpenStringEnum<TerminateCaptions>
{
    private TerminateCaptions(string value) : base(value)
    {
    }

    public static readonly TerminateCaptions EndOfInput = new("END_OF_INPUT");

    public static readonly TerminateCaptions Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEndOfInput,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EndOfInput => onEndOfInput(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEndOfInput, Action onDisabled, Action<string> otherwise)
    {
        if (this == EndOfInput) onEndOfInput();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
