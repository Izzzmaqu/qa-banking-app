# QA Online Banking Project (BancaEnLinea)

This repository contains a university Verification and Validation (QA) project. We were provided with a base web application (`BancaEnLinea`), representing a simulated online banking system. Our objective was to design, implement, and execute a comprehensive testing strategy to evaluate its quality, find defects, and assure proper functionality.

## Project Structure

The solution consists of three main projects:

1. **`BancaEnLinea` (Base Application):**
   The source application provided to us. It is an ASP.NET Core web application that simulates a banking environment where users can log in, view dashboards, manage beneficiaries, and make transfers. 
   *(Note: This code was the target of our testing and intentionally contains some defects, such as hardcoded credentials, for QA finding purposes).*

2. **`UnitTest` (Unit Testing):**
   Contains the unit tests aimed at validating the business logic and services (e.g., `AuthService`, `HistorialService`). We verified scenarios such as valid/invalid logins and proper file generation, reporting inconsistencies between requirements and actual model implementations.

3. **`BancaEnLinea.Automatizacion` (E2E Automation Testing):**
   Contains the automated End-to-End tests built with Selenium WebDriver. These scripts simulate real user interactions via the browser to validate entire flows like the login process, dashboard rendering, and overall UI state.

## Tech Stack

- **Target Application:** ASP.NET Core 8.0, C#, Razor Pages, Bootstrap.
- **Unit Testing:** xUnit.
- **E2E Automation:** Selenium WebDriver, Chrome/Edge Drivers.

## General Testing Context & Findings

As part of the Quality Assurance process, we identified and reported several findings instead of modifying the source code to artificially pass tests:
- **Security & UI Defects:** Found hardcoded credentials exposed in the UI (`Login.cshtml`). Workarounds like `.Clear()` were implemented in automated tests to continue flow validation without altering the base app.
- **Requirement Discrepancies:** Identified missing properties in the data models (e.g., `Role` required by tests but not existing in `User.cs`, handled and documented properly) during unit testing.

## How to Run

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022+ or Visual Studio Code
- Appropriate browser drivers (e.g., ChromeDriver) for Selenium if running UI tests.

### Running the Application
1. Open up the solution in Visual Studio.
2. Set `BancaEnLinea` as the Startup Project.
3. Run the application (F5 or Ctrl+F5).

### Running the Tests

To execute all tests (Unit and Automation) from the command line, navigate to the solution root folder and run:

    dotnet test

If you want to run specifically the Unit Tests or the Automation Tests separately, you can do so by targeting their specific projects:

**Run only Unit Tests:**

    dotnet test UnitTest/UnitTest.csproj

**Run only E2E Automation Tests:**

    dotnet test BancaEnLinea.Automatizacion/BancaEnLinea.Automatizacion.csproj


**Using Visual Studio:**  
Alternatively, you can open the **Test Explorer** (`Test > Test Explorer`) in Visual Studio and click **Run All** to execute the suites visually.
