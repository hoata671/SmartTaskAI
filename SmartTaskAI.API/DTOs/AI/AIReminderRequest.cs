using System.ComponentModel.DataAnnotations;

namespace SmartTaskAI.API.DTOs.AI;

public sealed class AIReminderRequest
{
    [Range(1, 30)]
    public int LookAheadDays { get; set; } = 7;
}
