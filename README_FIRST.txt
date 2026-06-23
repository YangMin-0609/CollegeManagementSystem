STUDENT INFORMATION MANAGEMENT SYSTEM (SIMS)
README FIRST - PROJECT SETUP AND RUN INSTRUCTIONS
================================================

Project type : ASP.NET Web Forms Web Application
Language     : C#
Framework    : .NET Framework 4.7.2
Database     : Microsoft SQL Server LocalDB (SIMSDB)
IDE          : Visual Studio 2022


1. BEFORE OPENING THE PROJECT
=============================

Required software:

1. Windows 10 or Windows 11.
2. Visual Studio 2022 with the "ASP.NET and web development" workload.
3. .NET Framework 4.7.2 Developer Pack / Targeting Pack.
4. Microsoft SQL Server Express LocalDB.
5. SQL Server Management Studio (SSMS) is recommended for running the SQL file.

Important: Extract the ZIP completely before opening the project. Do not open
or run the project directly from inside the ZIP archive.


2. PROJECT CONTENTS
===================

CollegeManagementSystem.slnx
    Visual Studio solution file.

CollegeManagementSystem\CollegeManagementSystem.csproj
    ASP.NET Web Forms project file. Open this file directly if the installed
    Visual Studio version does not support the .slnx solution format.

SIMSDB_Combined_Setup.sql
    Creates a new SIMSDB database, all required tables, relationships and
    demonstration accounts. This is the recommended script for a new computer.

SIMSDB_Merge_Existing.sql
    Upgrades an earlier Lecturer SIMSDB. Use this only when an older SIMSDB
    already exists and contains data that must be retained.

README_FIRST.txt
    This setup guide.


3. CREATE OR PREPARE THE DATABASE
=================================

The project uses this SQL Server instance and database:

    Server   : (localdb)\MSSQLLocalDB
    Database : SIMSDB
    Security : Windows / Integrated Security

Open SSMS and connect using:

    Server name    : (localdb)\MSSQLLocalDB
    Authentication : Windows Authentication

Choose ONE database option only. Do not run both scripts.

OPTION A - NEW COMPUTER / SIMSDB DOES NOT EXIST (RECOMMENDED)
-------------------------------------------------------------

1. Open SIMSDB_Combined_Setup.sql in SSMS.
2. Confirm the connected server is (localdb)\MSSQLLocalDB.
3. Select Execute to run the complete script once.
4. Refresh Databases and confirm that SIMSDB is available.

The script already contains:

    CREATE DATABASE SIMSDB;
    GO
    USE SIMSDB;
    GO

No second database script is required for a fresh setup.

OPTION B - AN EARLIER LECTURER SIMSDB ALREADY EXISTS
----------------------------------------------------

1. Back up the existing database if it contains important data.
2. Open SIMSDB_Merge_Existing.sql.
3. Confirm the connected server is (localdb)\MSSQLLocalDB.
4. Execute the script once.

This migration script begins with USE SIMSDB and upgrades the existing schema.
It should not be run after the clean combined setup.


4. OPEN THE CODE IN VISUAL STUDIO
=================================

1. Open CollegeManagementSystem.slnx with Visual Studio 2022.
2. If Visual Studio cannot open .slnx, open this file instead:

       CollegeManagementSystem\CollegeManagementSystem.csproj

3. If prompted, install the .NET Framework 4.7.2 targeting pack.
4. In Solution Explorer, right-click the CollegeManagementSystem project and
   choose "Set as Startup Project".
5. Restore the NuGet package when Visual Studio prompts you. If it does not:

       Right-click Solution > Restore NuGet Packages

   The project uses Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1.
6. Build the project:

       Build > Build Solution


5. RUN THE WEB APPLICATION
==========================

1. Confirm Account/Login.aspx is the start page. It is already specified in
   CollegeManagementSystem.csproj.user.
2. If a different page opens, right-click Account/Login.aspx in Solution
   Explorer and choose "Set As Start Page".
3. Press F5 to run with debugging, or Ctrl+F5 to run without debugging.
4. Visual Studio will start IIS Express and open the login page in a browser.
5. The localhost port may be different on another computer. This is normal.


6. DEMONSTRATION LOGIN ACCOUNTS
===============================

HOP / Admin
    Email    : hop@gmail.com
    Password : hop123

Lecturer
    Email    : john@college.com
    Password : lecturer123

Student
    Email    : ahmad@student.com
    Password : student123

The shared login page identifies the role and redirects the user to the correct
HOP, Lecturer or Student dashboard.


7. DATABASE CONNECTION USED BY THE CODE
=======================================

CollegeManagementSystem\Web.config contains three legacy connection-string
names. They all connect to the same database:

    Data Source=(localdb)\MSSQLLocalDB
    Initial Catalog=SIMSDB
    Integrated Security=True

CollegeDBConnectionString, CollegeDB and AssignmentDB are connection-string
keys only. They are not separate databases.


8. MAIN MODULES
===============

Account\
    Shared role-based login page.

HOP\
    Programme, course, subject, enrolment, calendar, announcement and report
    management.

Lecturer\
    Lecturer profile, assigned courses, registered students, attendance,
    assessment marks, academic progress and announcements.

Student pages
    Student dashboard, academic information, CGPA and related student
    functions.


9. COMMON SETUP PROBLEMS
========================

ERROR: "Database 'SIMSDB' already exists"
    SIMSDB_Combined_Setup.sql was run more than once or the database already
    exists. Do not run the CREATE DATABASE script again. Use the existing
    database, or use SIMSDB_Merge_Existing.sql only when upgrading an older
    Lecturer database.

ERROR: "Cannot open database SIMSDB requested by the login"
    The SQL script was probably executed on a different SQL Server instance.
    Run it on (localdb)\MSSQLLocalDB because Web.config connects to that instance.

ERROR: Visual Studio cannot open CollegeManagementSystem.slnx
    Update Visual Studio 2022, or open
    CollegeManagementSystem\CollegeManagementSystem.csproj directly.

ERROR: .NET Framework 4.7.2 reference assemblies are missing
    Install the .NET Framework 4.7.2 Developer Pack / Targeting Pack through
    Visual Studio Installer.

ERROR: Microsoft.CodeDom.Providers.DotNetCompilerPlatform is missing
    Restore NuGet packages, clean the solution and rebuild it.

ERROR: Login reports invalid credentials
    Confirm that the selected SQL script completed successfully and that the
    SIMSDB Users table contains the demonstration accounts.


10. IMPORTANT NOTES FOR EVALUATION
==================================

- The database and accounts are demonstration data for academic assessment.
- The project is designed to run locally through IIS Express and LocalDB.
- Execute only one SQL setup path: clean setup OR existing-database migration.
- Do not rename SIMSDB unless Web.config is updated to use the new name.
- Account/Login.aspx is the intended entry point for all roles.

END OF README
=============
