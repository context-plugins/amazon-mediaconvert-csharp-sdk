using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional field, defaults to DEFAULT. Specify DEFAULT for this operation to return your endpoints if any exist, or to create an endpoint for you and return it if one doesn't already exist. Specify GET_ONLY to return your endpoints if any exist, or an empty list if none exist.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Default = new("DEFAULT");

    public static readonly Mode GetOnly = new("GET_ONLY");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onGetOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == GetOnly => onGetOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onGetOnly, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == GetOnly) onGetOnly();
        else otherwise(Value);
    }
}
