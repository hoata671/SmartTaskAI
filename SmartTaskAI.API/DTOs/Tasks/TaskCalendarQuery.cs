using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Validators;

namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class TaskCalendarQuery
{
    [AllowedStringValues(CalendarViews.Day, CalendarViews.Week, CalendarViews.Month)]
    public string View { get; set; } = CalendarViews.Month;

    public DateTime? Date { get; set; }
}
