using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Respond to AFD to specify how the service changes the video itself in response to AFD values in the input. * Choose Respond to clip the input video frame according to the AFD value, input display aspect ratio, and output display aspect ratio. * Choose Passthrough to include the input AFD values. Do not choose this when AfdSignaling is set to NONE. A preferred implementation of this workflow is to set RespondToAfd to and set AfdSignaling to AUTO. * Choose None to remove all input AFD values from this output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RespondToAfd>))]
public sealed class RespondToAfd : OpenStringEnum<RespondToAfd>
{
    private RespondToAfd(string value) : base(value)
    {
    }

    public static readonly RespondToAfd None = new("NONE");

    public static readonly RespondToAfd Respond = new("RESPOND");

    public static readonly RespondToAfd Passthrough = new("PASSTHROUGH");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onRespond,
        Func<TResult> onPassthrough,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Respond => onRespond(),
            _ when this == Passthrough => onPassthrough(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onRespond, Action onPassthrough, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Respond) onRespond();
        else if (this == Passthrough) onPassthrough();
        else otherwise(Value);
    }
}
