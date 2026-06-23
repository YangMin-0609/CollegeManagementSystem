SIMS COMBINED PROJECT - READ THIS FIRST
=======================================

This package combines:
- HOP / Admin module from CollegeManagementSystem
- Student module from CollegeManagementSystem
- Lecturer module from SoftwareEngineering_ASG

All modules now use one database named SIMSDB and one role-based login page.

IMPORTANT: CHOOSE ONLY ONE DATABASE SCRIPT
==========================================

OPTION A - YOU ALREADY CREATED SIMSDB
-------------------------------------
Run:

    SIMSDB_Merge_Existing.sql

This upgrades the earlier Lecturer SIMSDB by adding and migrating the fields and
tables needed by the HOP and Student modules. It does not drop tables or columns.

OPTION B - SIMSDB DOES NOT EXIST
--------------------------------
Run:

    SIMSDB_Combined_Setup.sql

This creates a clean combined SIMSDB from the beginning.

Do not run both scripts. Do not use the friend's original script.sql because it
contains the friend's personal C:\Users\boonj database file path and creates
CollegeDB instead of SIMSDB.

OPEN THE PROJECT
================

1. Extract the ZIP completely. Do not open the solution from inside the ZIP.
2. Open CollegeManagementSystem.slnx.
3. Run the database script described above in SSMS.
4. Start the project. Account/Login.aspx is configured as the start page.

DATABASE CONNECTION
===================

Web.config uses:

    Data Source=(localdb)\MSSQLLocalDB
    Initial Catalog=SIMSDB

The three old connection-string names all point to this same database so every
module works without keeping separate databases.

TEST ACCOUNTS
=============

HOP / Admin
Email:    hop@gmail.com
Password: hop123

Lecturer
Email:    john@college.com
Password: lecturer123

Student
Email:    ahmad@student.com
Password: student123

The login page checks the Users table, creates the correct role session and then
automatically redirects to the HOP, Lecturer or Student dashboard.

MAIN DATABASE MERGE DECISIONS
=============================

- StudentEnrollment is the shared student-to-subject enrolment table.
- Subject.Lecturer_Id is the shared HOP-to-Lecturer subject assignment.
- SubjectMarks is shared by Lecturer marks entry and Student results.
- Performance stores the calculated course CGPA.
- ATTENDENCE retains the required spelling and now includes SubjectID.
- Announcement is shared by HOP and Lecturer; SubjectID is optional for HOP.
- Payment uses Amount while retaining the old Ammount field in migration mode.

VERIFICATION COMPLETED
======================

- Combined C# project compiled successfully with Visual Studio MSBuild.
- Both SQL files passed SQL Server T-SQL syntax validation.
- All Lecturer ASPX, code-behind, designer and CSS files are included in the
  combined Visual Studio project.
