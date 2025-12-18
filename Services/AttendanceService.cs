using Project4_EventApp.Models;

namespace Project4_EventApp.Services;

public class AttendanceService
{
    private List<EventRegistration> _registrations = new();
    private int _nextId = 1;

    public EventRegistration RegisterForEvent(EventRegistration registration)
    {
        registration.Id = _nextId++;
        registration.RegistrationDate = DateTime.UtcNow;
        _registrations.Add(registration);
        return registration;
    }

    public List<EventRegistration> GetRegistrationsBySessionId(string sessionId)
    {
        return _registrations.Where(r => r.SessionId == sessionId).ToList();
    }

    public List<EventRegistration> GetRegistrationsByEventId(int eventId)
    {
        return _registrations.Where(r => r.EventId == eventId).ToList();
    }

    public List<EventRegistration> GetAllRegistrations()
    {
        return _registrations.ToList();
    }

    public EventRegistration? GetRegistrationById(int registrationId)
    {
        return _registrations.FirstOrDefault(r => r.Id == registrationId);
    }

    public bool CheckInAttendee(int registrationId)
    {
        var registration = GetRegistrationById(registrationId);
        if (registration != null && !registration.IsCheckedIn)
        {
            registration.IsCheckedIn = true;
            registration.CheckInTime = DateTime.UtcNow;
            return true;
        }
        return false;
    }

    public int GetEventAttendanceCount(int eventId)
    {
        return _registrations
            .Where(r => r.EventId == eventId && r.IsCheckedIn)
            .Sum(r => r.NumberOfGuests + 1); // +1 for the primary attendee
    }

    public int GetTotalRegistrationsForEvent(int eventId)
    {
        return _registrations
            .Where(r => r.EventId == eventId)
            .Sum(r => r.NumberOfGuests + 1);
    }

    public bool IsAlreadyRegistered(int eventId, string email)
    {
        return _registrations.Any(r => r.EventId == eventId && 
                                       r.AttendeeEmail.Equals(email, StringComparison.OrdinalIgnoreCase));
    }
}

