# TaskFlow.Blazor

Lightweight .NET 10 Blazor Interactive Server frontend for the existing TaskFlow API.

## Configure API URL
Edit `appsettings.json` and set `ApiSettings:BaseUrl` to the URL printed by TaskFlow.Api.

## Run from repository root
Terminal 1:
```powershell
dotnet run --project TaskFlow.Api --urls "http://localhost:5023"
```
Terminal 2:
```powershell
dotnet run --project TaskFlow.Blazor
```
Open `http://localhost:5080`.

Pages: `/login`, `/register`, `/dashboard`, `/tasks`, `/tags`.

This frontend uses the existing API; it does not access EF Core or SQL Server directly. Tokens are held in a scoped in-memory Blazor circuit session, so refreshing/recreating the circuit requires signing in again. This is a development starter, not a production-hardened authentication implementation. Dashboard/task views request up to 100 records per call.
