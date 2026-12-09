# Car Insurance MVC Application

## Project Overview

This project is a beginner-friendly car insurance application built with ASP.NET MVC 5. Customers can create, view, edit, and delete insurance quote records. The quote is calculated on the server when a customer submits the Create form, and administrators can view all saved quotes on the Admin page.

## Technologies Used

- ASP.NET MVC 5 on .NET Framework 4.8
- Entity Framework 6 (Code First)
- SQL Server Express LocalDB
- Bootstrap 3
- C# and Razor views

## CRUD Features

The Insuree pages provide Create, Read, Update, and Delete operations for customer and vehicle information. Entity Framework stores the records in SQL Server LocalDB.

## Insurance Quote Calculator

The server starts each quote at $50 and applies the age, vehicle year, Porsche/model, speeding-ticket, DUI, and full-coverage rules. The quote field is not editable on the Create form.

## Admin View

The Admin page displays every saved quote with the customer's first name, last name, email address, and calculated quote.

## Screenshots

_Screenshot placeholder: add screenshots of the Create Quote form and Admin table here._

## Installation Instructions

Open `CarInsurance.sln` in Visual Studio with the ASP.NET and web development workload, .NET Framework 4.8 Developer Pack, and IIS Express installed. Restore NuGet packages, set `CarInsurance` as the startup project, and press F5 to run with IIS Express.

The default database connection uses the SQL Server Express LocalDB instance named `MSSQLLocalDB`. If that instance does not exist, open a Developer Command Prompt and run `sqllocaldb create MSSQLLocalDB` followed by `sqllocaldb start MSSQLLocalDB`. Entity Framework creates the `CarInsurance` database the first time the application reads or writes quotes.

## Usage Instructions

Use the Insuree pages to create, view, edit, or delete quote records. The quote is recalculated from the submitted customer and vehicle information on the server when a record is created. Open `/Insuree/Admin` to view all saved quotes.

Run the focused quote and application tests with `dotnet test CarInsurance.sln`.

## Skills Demonstrated

- ASP.NET MVC 5 controllers, Razor views, and CRUD workflows.
- Entity Framework 6 Code First data access and SQL Server LocalDB configuration.
- Server-side calculation, model validation, and protection from user-submitted quote values.
- Automated quote tests and local end-to-end testing.

## Lessons Learned

Business rules belong on the server, and calculated values should not be trusted from form submissions. Testing boundary conditions helps make age and vehicle surcharge rules predictable.

## Future Improvements

- Add authentication and authorization before exposing administrative quote data.
- Add database migrations only if the project later needs controlled schema upgrades.
- Add deployment-specific configuration and integration tests for a hosted SQL Server.
