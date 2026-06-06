# SessionGate - Authentication State Service

A simple .NET 10 Blazor Web App showing shared authentication state across components.

## Included requirements

- `AuthenticationStateService` stores `IsAuthenticated` and provides `LogIn()` and `LogOut()`.
- The service is registered as a singleton in `Program.cs`.
- `Login.razor` allows the user to log in or log out.
- `UserProfile.razor` displays a welcome message after login and a prompt when logged out.
- Interactive server rendering allows both components to update immediately.

## Open and run

Open `SessionGate.slnx` in Visual Studio, or from the project folder run:

```bash
dotnet run
```

The solution uses `.slnx`; no `.sln` file is included.
