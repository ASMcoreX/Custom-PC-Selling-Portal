Custom PC Selling Portal - Setup Instructions

1. Database Setup:
   - Make sure you have SQL Server installed (e.g., SQLExpress or LocalDB).
   - Open SQL Server Management Studio (SSMS) or Azure Data Studio.
   - Run the script `schema.sql` to create the `CustomPCPortalDB` database and tables.

2. Running the Application:
   - Ensure you have the .NET SDK installed.
   - The application is a WinForms .NET application written in Visual Basic.
   - Open a terminal/command prompt and navigate to the `CustomPCPortal` project folder.
   - To build and run, execute: `dotnet run`
   - Alternatively, you can open the folder in Visual Studio and click "Start".

3. Connection String:
   - By default, the application connects to `(localdb)\MSSQLLocalDB` (useful for VS 2022).
   - If using SQL Express, you might need to update the connection string inside `DatabaseHelper.vb`. Change it to: `Server=.\SQLEXPRESS;Database=CustomPCPortalDB;Trusted_Connection=True;`
