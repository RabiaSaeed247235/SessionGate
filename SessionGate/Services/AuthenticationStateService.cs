namespace SessionGate.Services;

public sealed class AuthenticationStateService
{
    public bool IsAuthenticated { get; private set; }

    public event Action? StateChanged;

    public void LogIn()
    {
        if (IsAuthenticated)
        {
            return;
        }

        IsAuthenticated = true;
        StateChanged?.Invoke();
    }

    public void LogOut()
    {
        if (!IsAuthenticated)
        {
            return;
        }

        IsAuthenticated = false;
        StateChanged?.Invoke();
    }
}
