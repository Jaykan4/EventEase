using System.ComponentModel.DataAnnotations;

namespace Project4_EventApp.Models;

public class EventRegistration
{
    public int Id { get; set; }
    
    [Required]
    public int EventId { get; set; }
    
    [Required]
    [StringLength(200)]
    public string AttendeeName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string AttendeeEmail { get; set; } = string.Empty;
    
    [Required]
    [Phone]
    [StringLength(20)]
    public string AttendeePhone { get; set; } = string.Empty;
    
    [Range(1, 20)]
    public int NumberOfGuests { get; set; } = 1;
    
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    
    public string SessionId { get; set; } = string.Empty;
    
    public bool IsCheckedIn { get; set; } = false;
    
    public DateTime? CheckInTime { get; set; }
}

