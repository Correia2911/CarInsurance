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

## Running the Application

Open `CarInsurance.sln` in Visual Studio with the .NET Framework 4.8 Developer Pack and IIS Express installed, restore NuGet packages, and run the web project. The default database connection uses SQL Server Express LocalDB and is created when the application first accesses the database.
