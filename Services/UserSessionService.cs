using Project4_EventApp.Models;

namespace Project4_EventApp.Services;

public class UserSessionService
{
    private UserSession? _currentSession;

    public UserSession? CurrentSession => _currentSession;

    public UserSession CreateSession(string? userName = null, string? userEmail = null)
    {
        _currentSession = new UserSession
        {
            SessionId = Guid.NewGuid().ToString(),
            UserName = userName,
            UserEmail = userEmail,
            CreatedAt = DateTime.UtcNow,
            LastActivity = DateTime.UtcNow
        };
        
        return _currentSession;
    }

    public void UpdateSessionActivity()
    {
        if (_currentSession != null)
        {
            _currentSession.LastActivity = DateTime.UtcNow;
        }
    }

    public void UpdateUserInfo(string userName, string userEmail)
    {
        if (_currentSession != null)
        {
            _currentSession.UserName = userName;
            _currentSession.UserEmail = userEmail;
            _currentSession.LastActivity = DateTime.UtcNow;
        }
    }

    public bool IsSessionActive()
    {
        return _currentSession != null && _currentSession.IsActive;
    }

    public void ClearSession()
    {
        _currentSession = null;
    }
}

