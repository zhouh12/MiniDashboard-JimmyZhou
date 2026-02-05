# Mini Dashboard (WPF + .NET Web API)


https://github.com/user-attachments/assets/3c5c2d5b-2348-4ef1-8acf-76ac2643d54d


A clean, modular .NET solution featuring a WPF MVVM desktop application and a .NET Web API backend.

## Project Structure
- **MiniDashboard.Core**: Domain models (`Book`) and Business Logic Services (`IBookService`). Maps between DB entities and domain models.
- **MiniDashboard.Infrastructure**: Data persistence layer(or external services if required). Contains internal `BookEntity` and `IBookRepository` implementation. No external dependencies.
- **MiniDashboard.Api**: Minimal API layer (.NET 10) that registers routes via extension methods. Acts as the presentation layer for the backend.
- **MiniDashboard.App**: WPF Desktop Application (.NET 10) following MVVM. Connects to the API.
- **MiniDashboard.Tests**: Unit tests for services and ViewModels.
- **MiniDashboard.IntegrationTests**: End-to-end tests for the API endpoints.

## Prerequisites
- .NET 10 SDK

## How to Run

### 1. Run the Backend (API)
```bash
cd MiniDashboard.Api
dotnet run
```
The API will be available at `http://localhost:3000/swagger` (Swagger UI).

### 2. Run the Frontend (App)
```bash
cd MiniDashboard.App
dotnet run
```
*Note: As this is a WPF application, it requires a Windows environment to run the UI. The project files include `EnableWindowsTargeting` for development on non-Windows systems.*

## Testing
To run all tests:
```bash
dotnet test
```
*Note: WPF-specific unit tests (in MiniDashboard.Tests) require the Windows Desktop runtime to execute.*

