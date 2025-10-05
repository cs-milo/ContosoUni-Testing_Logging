# ContosoUniversity_Wk8
Contoso University – Week 8 Project
This version of the Contoso University app focuses on adding automated testing and structured logging. The project builds on the earlier weeks where CRUD operations, EF Core data access, and validation were already working.

## Overview

The app is an ASP.NET Core MVC project that uses Entity Framework Core for data access. Logging is set up through ILogger with console output so that key operations—like migrations, seeding, and CRUD actions—can be traced easily during development.

Two kinds of tests were added:
- Unit tests for small service methods.
- Integration tests using WebApplicationFactory<Program> to verify controller behavior end-to-end.

### Testing

All tests are located in the ContosoUniversity.Tests project.
Unit tests check that helper or service classes return the right values.
The integration test launches the real web host in memory and posts a new Student record, confirming that:
The form POST redirects correctly (Post-Redirect-Get pattern).
The data is saved to the in-memory test database.

To run the tests:
- Build the full solution.
- Open Test Explorer in Visual Studio.
- Click Run All Tests.
If everything is set up right, the output should show green checkmarks and a short log for the integration test.

#### Logging

The logger is configured in Program.cs with builder.Logging.AddConsole().
When the app runs, log messages appear in:
- Visual Studio → View → Output → ASP.NET Core Web Server, or the terminal window if you start it with dotnet run.

###### How to Run

Open ContosoUniversity.sln in Visual Studio 2022.
Build and press F5 to start the app.
The site opens at https://localhost:xxxx/Students.
Use the navigation links to add or edit Students.

######## Notes

In testing mode, the app switches from SQL Server to an in-memory database, which prevents migration conflicts and keeps tests isolated.
Migrations and XML seeding are skipped automatically when EnvironmentName == "Testing".
For normal development runs, migrations are applied and seed data is loaded automatically.

**This ReadMe was created with the help of of Chat GPT.**
