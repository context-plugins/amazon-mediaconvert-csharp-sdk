using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusSearchJobs>))]
public sealed class StatusSearchJobs : OpenStringEnum<StatusSearchJobs>
{
    private StatusSearchJobs(string value) : base(value)
    {
    }

    public static readonly StatusSearchJobs Submitted = new("SUBMITTED");

    public static readonly StatusSearchJobs Progressing = new("PROGRESSING");

    public static readonly StatusSearchJobs Complete = new("COMPLETE");

    public static readonly StatusSearchJobs Canceled = new("CANCELED");

    public static readonly StatusSearchJobs Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onProgressing,
        Func<TResult> onComplete,
        Func<TResult> onCanceled,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Progressing => onProgressing(),
            _ when this == Complete => onComplete(),
            _ when this == Canceled => onCanceled(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onProgressing,
        Action onComplete,
        Action onCanceled,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Progressing) onProgressing();
        else if (this == Complete) onComplete();
        else if (this == Canceled) onCanceled();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
