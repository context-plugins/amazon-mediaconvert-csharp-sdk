using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The status of the jobs query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetJobsQueryResultsResponse>))]
public sealed class StatusGetJobsQueryResultsResponse : OpenStringEnum<StatusGetJobsQueryResultsResponse>
{
    private StatusGetJobsQueryResultsResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetJobsQueryResultsResponse Submitted = new("SUBMITTED");

    public static readonly StatusGetJobsQueryResultsResponse Progressing = new("PROGRESSING");

    public static readonly StatusGetJobsQueryResultsResponse Complete = new("COMPLETE");

    public static readonly StatusGetJobsQueryResultsResponse Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onProgressing,
        Func<TResult> onComplete,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Progressing => onProgressing(),
            _ when this == Complete => onComplete(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onProgressing,
        Action onComplete,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Progressing) onProgressing();
        else if (this == Complete) onComplete();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
