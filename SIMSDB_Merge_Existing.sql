/*
   Use this file only when SIMSDB already exists from the earlier Lecturer project.
   It does not drop any table or column.
*/

USE SIMSDB;
GO

/* Users: add the fields used by the combined role login. */
IF COL_LENGTH('Users', 'Email') IS NULL
    ALTER TABLE Users ADD Email VARCHAR(255);

IF COL_LENGTH('Users', 'PasswordHash') IS NULL
    ALTER TABLE Users ADD PasswordHash VARCHAR(255);

IF COL_LENGTH('Users', 'CreatedAt') IS NULL
    ALTER TABLE Users ADD CreatedAt DATETIME DEFAULT GETDATE();

IF COL_LENGTH('Users', 'LastLogin') IS NULL
    ALTER TABLE Users ADD LastLogin DATETIME;
GO

UPDATE u
SET u.Email = l.Lecturer_Email
FROM Users u
INNER JOIN Lecturer l ON u.UserID = l.UserID
WHERE u.Email IS NULL;

UPDATE u
SET u.Email = s.Student_Email
FROM Users u
INNER JOIN Student s ON u.UserID = s.UserID
WHERE u.Email IS NULL;

UPDATE u
SET u.Email = h.HOP_Email
FROM Users u
INNER JOIN HOP h ON u.UserID = h.UserID
WHERE u.Email IS NULL;
GO

/* Known demonstration passwords used by the combined project. */
UPDATE Users
SET PasswordHash = 'pMP8tiXM8lV2Wv1eNUiDnoot5sWH1xJd+6c13aadviI='
WHERE Email = 'john@college.com';

UPDATE Users
SET PasswordHash = 'cDsKPWrXW2SaKK3efYPGJR2kV1SSY7x/9F7HCbCoRIs='
WHERE Email = 'ahmad@student.com';
GO

/* Create a HOP demonstration account if the existing database has none. */
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'hop@gmail.com')
BEGIN
    INSERT INTO Users (User_Role, Email, PasswordHash, IsActive)
    VALUES ('HOP', 'hop@gmail.com', 'rtzHYVWikNCnZJXmV7g4ue8t77ZKF0uylI/b/gED04Y=', 1);

    INSERT INTO HOP
    (HOP_Name, UserID, HOP_DOB, HOP_Email, HOP_PhoneNumber, HOP_JoinDate)
    VALUES
    ('Head of Programme', SCOPE_IDENTITY(), '1980-01-01',
     'hop@gmail.com', '0123456789', '2020-01-01');
END;
GO

/* Lecturer profile additions. */
IF COL_LENGTH('Lecturer', 'Lecturer_Department') IS NULL
    ALTER TABLE Lecturer ADD Lecturer_Department VARCHAR(200);

IF COL_LENGTH('Lecturer', 'Lecturer_OfficeRoom') IS NULL
    ALTER TABLE Lecturer ADD Lecturer_OfficeRoom VARCHAR(100);
GO

/* Student additions retained from the friend's schema. */
IF COL_LENGTH('Student', 'Student_Password') IS NULL
    ALTER TABLE Student ADD Student_Password NVARCHAR(255);

IF COL_LENGTH('Student', 'TwoFactorSecret') IS NULL
    ALTER TABLE Student ADD TwoFactorSecret NVARCHAR(MAX);
GO

/* Course and subject fields used by HOP management. */
IF COL_LENGTH('Course', 'Course_Code') IS NULL
    ALTER TABLE Course ADD Course_Code VARCHAR(50);
IF COL_LENGTH('Course', 'Course_Description') IS NULL
    ALTER TABLE Course ADD Course_Description VARCHAR(MAX);
IF COL_LENGTH('Course', 'Course_Date') IS NULL
    ALTER TABLE Course ADD Course_Date DATE;
IF COL_LENGTH('Course', 'Credits') IS NULL
    ALTER TABLE Course ADD Credits INT;
IF COL_LENGTH('Course', 'IsActive') IS NULL
    ALTER TABLE Course ADD IsActive BIT DEFAULT 1;
GO

UPDATE Course SET IsActive = 1 WHERE IsActive IS NULL;
GO

IF COL_LENGTH('Subject', 'Credits') IS NULL
    ALTER TABLE Subject ADD Credits INT;
IF COL_LENGTH('Subject', 'Semester') IS NULL
    ALTER TABLE Subject ADD Semester INT DEFAULT 1;
IF COL_LENGTH('Subject', 'Year') IS NULL
    ALTER TABLE Subject ADD Year INT DEFAULT 2026;
IF COL_LENGTH('Subject', 'Lecturer_Id') IS NULL
    ALTER TABLE Subject ADD Lecturer_Id INT;
GO

IF COL_LENGTH('Subject', 'CreditHours') IS NOT NULL
    EXEC ('UPDATE Subject SET Credits = CreditHours WHERE Credits IS NULL');

UPDATE Subject SET Credits = 3 WHERE Credits IS NULL;
UPDATE Subject SET Semester = 1 WHERE Semester IS NULL;
UPDATE Subject SET Year = 2026 WHERE Year IS NULL;

UPDATE sub
SET sub.Lecturer_Id = l.LecturerID
FROM Subject sub
INNER JOIN SubjectManagement sm ON sub.SubjectID = sm.SubjectID
INNER JOIN Lecturer l ON sm.UserID = l.UserID
WHERE sub.Lecturer_Id IS NULL;
GO

/* Standard student-to-subject enrolment table. */
IF OBJECT_ID('StudentEnrollment', 'U') IS NULL
BEGIN
    CREATE TABLE StudentEnrollment
    (
        EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
        StudentID INT NOT NULL,
        SubjectID INT NOT NULL,
        EnrollmentDate DATETIME DEFAULT GETDATE(),
        Status VARCHAR(20) DEFAULT 'Enrolled',
        DroppedDate DATETIME,
        FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
        FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID)
    );
END;
GO

IF OBJECT_ID('StudentSubjectEnrolment', 'U') IS NOT NULL
BEGIN
    INSERT INTO StudentEnrollment (StudentID, SubjectID, EnrollmentDate, Status)
    SELECT old.StudentID, old.SubjectID, GETDATE(),
           CASE WHEN old.EnrolmentStatus IN ('Approved', 'Enrolled') THEN 'Enrolled'
                ELSE old.EnrolmentStatus END
    FROM StudentSubjectEnrolment old
    WHERE NOT EXISTS
    (
        SELECT 1 FROM StudentEnrollment currentRow
        WHERE currentRow.StudentID = old.StudentID
          AND currentRow.SubjectID = old.SubjectID
    );
END;
GO

/* Attendance must identify its subject. */
IF COL_LENGTH('ATTENDENCE', 'SubjectID') IS NULL
    ALTER TABLE ATTENDENCE ADD SubjectID INT;
GO

/* One marks table is shared by Lecturer and Student modules. */
IF OBJECT_ID('SubjectMarks', 'U') IS NULL
BEGIN
    CREATE TABLE SubjectMarks
    (
        MarkID INT IDENTITY(1,1) PRIMARY KEY,
        StudentID INT NOT NULL,
        SubjectID INT NOT NULL,
        UserID INT,
        CourseworkMark DECIMAL(5,2),
        FinalExamMark DECIMAL(5,2),
        Marks DECIMAL(5,2) NOT NULL,
        Grade VARCHAR(5),
        GradePoint DECIMAL(3,2) NOT NULL,
        PublishStatus BIT DEFAULT 0,
        RecordedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
        FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID)
    );
END;
GO

IF OBJECT_ID('Assessment', 'U') IS NOT NULL
BEGIN
    INSERT INTO SubjectMarks
    (StudentID, SubjectID, UserID, CourseworkMark, FinalExamMark,
     Marks, Grade, GradePoint, PublishStatus, RecordedAt)
    SELECT a.StudentID, a.SubjectID, a.UserID, a.CourseworkMark, a.FinalExamMark,
           ISNULL(a.TotalMark, 0), a.Grade, ISNULL(a.GPA, 0),
           a.PublishStatus, ISNULL(a.UpdatedDate, GETDATE())
    FROM Assessment a
    WHERE NOT EXISTS
    (
        SELECT 1 FROM SubjectMarks sm
        WHERE sm.StudentID = a.StudentID AND sm.SubjectID = a.SubjectID
    );
END;
GO

/* Reuse the existing Announcement table and add the friend's fields. */
IF COL_LENGTH('Announcement', 'Content') IS NULL
    ALTER TABLE Announcement ADD Content VARCHAR(MAX);
IF COL_LENGTH('Announcement', 'TargetRole') IS NULL
    ALTER TABLE Announcement ADD TargetRole VARCHAR(50) DEFAULT 'All';
IF COL_LENGTH('Announcement', 'PostedDate') IS NULL
    ALTER TABLE Announcement ADD PostedDate DATETIME DEFAULT GETDATE();
IF COL_LENGTH('Announcement', 'ExpiryDate') IS NULL
    ALTER TABLE Announcement ADD ExpiryDate DATETIME;
IF COL_LENGTH('Announcement', 'IsActive') IS NULL
    ALTER TABLE Announcement ADD IsActive BIT DEFAULT 1;
GO

IF COL_LENGTH('Announcement', 'Message') IS NOT NULL
    EXEC ('UPDATE Announcement SET Content = Message WHERE Content IS NULL');
IF COL_LENGTH('Announcement', 'CreatedDate') IS NOT NULL
    EXEC ('UPDATE Announcement SET PostedDate = CreatedDate WHERE PostedDate IS NULL');

UPDATE Announcement SET Content = '' WHERE Content IS NULL;
UPDATE Announcement SET TargetRole = 'All' WHERE TargetRole IS NULL;
UPDATE Announcement SET PostedDate = GETDATE() WHERE PostedDate IS NULL;
UPDATE Announcement SET IsActive = 1 WHERE IsActive IS NULL;
GO

IF OBJECT_ID('AcademicCalendar', 'U') IS NULL
BEGIN
    CREATE TABLE AcademicCalendar
    (
        CalendarID INT IDENTITY(1,1) PRIMARY KEY,
        EventName VARCHAR(255) NOT NULL,
        EventDate DATE NOT NULL,
        Description VARCHAR(MAX),
        EventType VARCHAR(50) NOT NULL,
        IsActive BIT DEFAULT 1
    );
END;
GO

/* Correct the Payment spelling without removing the original column. */
IF COL_LENGTH('Payment', 'Amount') IS NULL
    ALTER TABLE Payment ADD Amount DECIMAL(10,2);

IF COL_LENGTH('Payment', 'Ammount') IS NOT NULL
BEGIN
    EXEC ('UPDATE Payment SET Amount = Ammount WHERE Amount IS NULL');
    ALTER TABLE Payment ALTER COLUMN Ammount INT NULL;
END;
GO

SELECT 'Existing SIMSDB merged successfully.' AS Result;
GO
