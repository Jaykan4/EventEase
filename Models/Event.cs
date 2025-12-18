using System.ComponentModel.DataAnnotations;

namespace Project4_EventApp.Models;

public class Event
{
    [Range(1, int.MaxValue, ErrorMessage = "Event ID must be greater than 0")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Event name must be between 3 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event date is required")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Event location is required")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Location must be between 3 and 300 characters")]
    public string Location { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    public bool IsValid => Id > 0 
        && !string.IsNullOrWhiteSpace(Name) 
        && Name.Length >= 3 
        && !string.IsNullOrWhiteSpace(Location) 
        && Location.Length >= 3
        && Date != default(DateTime);
}

