using Project4_EventApp.Models;

namespace Project4_EventApp.Services;

public class EventService
{
    private List<Event> _events = new()
    {
        new Event
        {
            Id = 1,
            Name = "Tech Conference 2024",
            Date = new DateTime(2024, 6, 15, 9, 0, 0),
            Location = "Convention Center, San Francisco",
            Description = "Join us for the largest tech conference of the year featuring industry leaders and innovative workshops."
        },
        new Event
        {
            Id = 2,
            Name = "Summer Music Festival",
            Date = new DateTime(2024, 7, 20, 14, 0, 0),
            Location = "Central Park, New York",
            Description = "Enjoy a day of live music with top artists from around the world."
        },
        new Event
        {
            Id = 3,
            Name = "Business Networking Dinner",
            Date = new DateTime(2024, 5, 10, 18, 30, 0),
            Location = "Grand Hotel, Chicago",
            Description = "Network with professionals and enjoy a fine dining experience."
        },
        new Event
        {
            Id = 4,
            Name = "Charity Gala",
            Date = new DateTime(2024, 8, 5, 19, 0, 0),
            Location = "Metropolitan Ballroom, Los Angeles",
            Description = "A night of elegance supporting local charities and community initiatives."
        }
    };

    public List<Event> GetEvents()
    {
        return _events;
    }

    public Event? GetEventById(int id)
    {
        return _events.FirstOrDefault(e => e.Id == id);
    }
}

