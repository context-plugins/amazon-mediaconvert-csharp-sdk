using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PageType>))]
public sealed class PageType : OpenStringEnum<PageType>
{
    private PageType(string value) : base(value)
    {
    }

    public static readonly PageType PageTypeInitial = new("PAGE_TYPE_INITIAL");

    public static readonly PageType PageTypeSubtitle = new("PAGE_TYPE_SUBTITLE");

    public static readonly PageType PageTypeAddlInfo = new("PAGE_TYPE_ADDL_INFO");

    public static readonly PageType PageTypeProgramSchedule = new("PAGE_TYPE_PROGRAM_SCHEDULE");

    public static readonly PageType PageTypeHearingImpairedSubtitle = new("PAGE_TYPE_HEARING_IMPAIRED_SUBTITLE");

    public TResult Match<TResult>(Func<TResult> onPageTypeInitial,
        Func<TResult> onPageTypeSubtitle,
        Func<TResult> onPageTypeAddlInfo,
        Func<TResult> onPageTypeProgramSchedule,
        Func<TResult> onPageTypeHearingImpairedSubtitle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PageTypeInitial => onPageTypeInitial(),
            _ when this == PageTypeSubtitle => onPageTypeSubtitle(),
            _ when this == PageTypeAddlInfo => onPageTypeAddlInfo(),
            _ when this == PageTypeProgramSchedule => onPageTypeProgramSchedule(),
            _ when this == PageTypeHearingImpairedSubtitle => onPageTypeHearingImpairedSubtitle(),
            _ => otherwise(Value)
        };

    public void Match(Action onPageTypeInitial,
        Action onPageTypeSubtitle,
        Action onPageTypeAddlInfo,
        Action onPageTypeProgramSchedule,
        Action onPageTypeHearingImpairedSubtitle,
        Action<string> otherwise)
    {
        if (this == PageTypeInitial) onPageTypeInitial();
        else if (this == PageTypeSubtitle) onPageTypeSubtitle();
        else if (this == PageTypeAddlInfo) onPageTypeAddlInfo();
        else if (this == PageTypeProgramSchedule) onPageTypeProgramSchedule();
        else if (this == PageTypeHearingImpairedSubtitle) onPageTypeHearingImpairedSubtitle();
        else otherwise(Value);
    }
}
