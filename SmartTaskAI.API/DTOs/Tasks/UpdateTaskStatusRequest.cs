using System.ComponentModel.DataAnnotations;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Validators;

namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class UpdateTaskStatusRequest
{
    [Required]
    [AllowedStringValues(TaskStatuses.Pending, TaskStatuses.InProgress, TaskStatuses.Completed)]
    public string Status { get; set; } = TaskStatuses.Pending;
}
