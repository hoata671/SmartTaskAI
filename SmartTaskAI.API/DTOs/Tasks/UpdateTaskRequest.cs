using System.ComponentModel.DataAnnotations;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Validators;

namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class UpdateTaskRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [AllowedStringValues(TaskStatuses.Pending, TaskStatuses.InProgress, TaskStatuses.Completed)]
    public string Status { get; set; } = TaskStatuses.Pending;

    [Required]
    [AllowedStringValues(TaskPriorities.Low, TaskPriorities.Medium, TaskPriorities.Urgent)]
    public string Priority { get; set; } = TaskPriorities.Medium;

    [Required]
    [NotDefaultDate]
    public DateTime Deadline { get; set; }
}
