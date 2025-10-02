using System;
using System.ComponentModel.DataAnnotations;

public class Incident
{
    public int Id { get; set; }
    [Required]
    public string TrainNumber { get; set; } = string.Empty;
    public string? TrainName { get; set; }
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    public string Reason { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public int? DelayMinutes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
