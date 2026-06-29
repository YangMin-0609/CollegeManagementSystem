CREATE DATABASE SIMSDB;
GO

USE SIMSDB;
GO

/* =========================
   USERS AND ROLE PROFILES
   ========================= */

CREATE TABLE Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    User_Role VARCHAR(50) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    LastLogin DATETIME
);

CREATE TABLE HOP
(
    HOPID INT IDENTITY(1,1) PRIMARY KEY,
    HOP_Name VARCHAR(200) NOT NULL,
    UserID INT NOT NULL,
    HOP_DOB DATE NOT NULL,
    HOP_Email VARCHAR(500) NOT NULL,
    HOP_PhoneNumber VARCHAR(200) NOT NULL,
    HOP_JoinDate VARCHAR(200) NOT NULL,

    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

CREATE TABLE Lecturer
(
    LecturerID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    Lecturer_Name VARCHAR(200) NOT NULL,
    Lecturer_DOB DATE NOT NULL,
    Lecturer_Email VARCHAR(100) NOT NULL,
    Lecturer_JoinDate DATE NOT NULL,
    Lecturer_PhoneNumber VARCHAR(200) NOT NULL,
    Lecturer_Department VARCHAR(200),
    Lecturer_OfficeRoom VARCHAR(100),

    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

CREATE TABLE Student
(
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    Student_Name VARCHAR(200) NOT NULL,
    Student_DOB DATE NOT NULL,
    Student_Email VARCHAR(200) NOT NULL,
    Student_PhoneNumber VARCHAR(200) NOT NULL,
    Student_EnrolmentYear DATE NOT NULL,
    Student_EnrolmentStatus BIT NOT NULL,
    Student_Password NVARCHAR(255),
    TwoFactorSecret NVARCHAR(MAX),

    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

/* =========================
   COURSE AND ENROLMENT
   ========================= */

CREATE TABLE Course
(
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    Course_Name VARCHAR(200) NOT NULL,
    Course_Code VARCHAR(50),
    Course_Description VARCHAR(MAX),
    Course_Date DATE,
    Credits INT,
    IsActive BIT DEFAULT 1
);

CREATE TABLE Subject
(
    SubjectID INT IDENTITY(1,1) PRIMARY KEY,
    Subject_Name VARCHAR(200) NOT NULL,
    CourseID INT NOT NULL,
    Subject_Code VARCHAR(50),
    Lecturer_Id INT,
    Credits INT DEFAULT 3,
    Semester INT DEFAULT 1,
    Year INT DEFAULT 2026,

    FOREIGN KEY (CourseID) REFERENCES Course(CourseID),
    FOREIGN KEY (Lecturer_Id) REFERENCES Lecturer(LecturerID)
);

CREATE TABLE CourseManagement
(
    CourseManagementID INT IDENTITY(1,1) PRIMARY KEY,
    CourseID INT NOT NULL,
    UserID INT NOT NULL,

    FOREIGN KEY (CourseID) REFERENCES Course(CourseID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

CREATE TABLE SubjectManagement
(
    SubjectManagementID INT IDENTITY(1,1) PRIMARY KEY,
    SubjectID INT NOT NULL,
    UserID INT NOT NULL,

    FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

CREATE TABLE StudentEnrollment
(
    EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    SubjectID INT NOT NULL,
    EnrollmentDate DATETIME DEFAULT GETDATE(),
    Status VARCHAR(20) DEFAULT 'Enrolled',
    DroppedDate DATETIME,

    FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
    FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID),
    UNIQUE (StudentID, SubjectID)
);

/* =========================
   ATTENDANCE AND PERFORMANCE
   ========================= */

CREATE TABLE ATTENDENCE
(
    AttendenceID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    UserID INT NOT NULL,
    SubjectID INT NOT NULL,
    AttendenceDate DATE NOT NULL,
    Attendence BIT NOT NULL,

    FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID),
    UNIQUE (StudentID, SubjectID, AttendenceDate)
);

CREATE TABLE SubjectMarks
(
    MarkID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    SubjectID INT NOT NULL,
    UserID INT NOT NULL,
    CourseworkMark DECIMAL(5,2),
    FinalExamMark DECIMAL(5,2),
    Marks DECIMAL(5,2) NOT NULL,
    Grade VARCHAR(5),
    GradePoint DECIMAL(3,2) NOT NULL,
    PublishStatus BIT DEFAULT 0,
    RecordedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
    FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    UNIQUE (StudentID, SubjectID)
);

CREATE TABLE Performance
(
    PerformanceID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    CourseID INT NOT NULL,
    StudentID INT NOT NULL,
    CGPA VARCHAR(20) NOT NULL,

    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (CourseID) REFERENCES Course(CourseID),
    FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
    UNIQUE (UserID, CourseID, StudentID)
);

/* =========================
   ANNOUNCEMENTS AND CALENDAR
   ========================= */

CREATE TABLE Announcement
(
    AnnouncementID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    SubjectID INT NULL,
    Title VARCHAR(255) NOT NULL,
    Message VARCHAR(MAX) NOT NULL,
    Content VARCHAR(MAX) NOT NULL,
    TargetRole VARCHAR(50) DEFAULT 'All',
    CreatedDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (SubjectID) REFERENCES Subject(SubjectID)
);

CREATE TABLE AcademicCalendar
(
    CalendarID INT IDENTITY(1,1) PRIMARY KEY,
    EventName VARCHAR(255) NOT NULL,
    EventDate DATE NOT NULL,
    Description VARCHAR(MAX),
    EventType VARCHAR(50) NOT NULL,
    IsActive BIT DEFAULT 1
);

/* =========================
   PAYMENT
   ========================= */

CREATE TABLE Payment
(
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    Ammount INT,
    PaymentDate DATE NOT NULL,
    PaymentMethod VARCHAR(200) NOT NULL,
    PaymentStatus BIT NOT NULL,

    FOREIGN KEY (StudentID) REFERENCES Student(StudentID)
);

CREATE TABLE FeeManagement
(
    FeeID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    StudentID INT NOT NULL,
    PaymentID INT NOT NULL,
    PaymentYear INT NOT NULL,
    Semester INT NOT NULL,
    PayMethod VARCHAR(200) NOT NULL,
    PayStatus BIT NOT NULL,

    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (StudentID) REFERENCES Student(StudentID),
    FOREIGN KEY (PaymentID) REFERENCES Payment(PaymentID)
);

/* =========================
   DEMONSTRATION ACCOUNTS
   ========================= */

INSERT INTO Users
(User_Role, Email, PasswordHash, IsActive)
VALUES
('HOP', 'hop@gmail.com', 'rtzHYVWikNCnZJXmV7g4ue8t77ZKF0uylI/b/gED04Y=', 1);

INSERT INTO HOP
(HOP_Name, UserID, HOP_DOB, HOP_Email, HOP_PhoneNumber, HOP_JoinDate)
VALUES
('Head of Programme', 1, '1980-01-01', 'hop@gmail.com', '0123456789', '2020-01-01');

INSERT INTO Users
(User_Role, Email, PasswordHash, IsActive)
VALUES
('Lecturer', 'john@college.com', 'pMP8tiXM8lV2Wv1eNUiDnoot5sWH1xJd+6c13aadviI=', 1);

INSERT INTO Lecturer
(UserID, Lecturer_Name, Lecturer_DOB, Lecturer_Email, Lecturer_JoinDate,
 Lecturer_PhoneNumber, Lecturer_Department, Lecturer_OfficeRoom)
VALUES
(2, 'John Tan', '1985-05-15', 'john@college.com', '2020-01-06',
 '0123456789', 'Computer Science', 'B-201');

INSERT INTO Users
(User_Role, Email, PasswordHash, IsActive)
VALUES
('Student', 'ahmad@student.com', 'cDsKPWrXW2SaKK3efYPGJR2kV1SSY7x/9F7HCbCoRIs=', 1);

INSERT INTO Student
(UserID, Student_Name, Student_DOB, Student_Email, Student_PhoneNumber,
 Student_EnrolmentYear, Student_EnrolmentStatus)
VALUES
(3, 'Ahmad', '2005-03-20', 'ahmad@student.com', '01122334455', '2025-01-01', 1);

INSERT INTO Course
(Course_Name, Course_Code, Course_Description, Credits, IsActive)
VALUES
('Diploma in Information Technology', 'DIT', 'Diploma programme in information technology', 90, 1);

INSERT INTO Subject
(Subject_Name, CourseID, Subject_Code, Lecturer_Id, Credits, Semester, Year)
VALUES
('Programming Fundamentals', 1, 'CS101', 1, 3, 1, 2026);

INSERT INTO SubjectManagement
(SubjectID, UserID)
VALUES
(1, 2);

INSERT INTO StudentEnrollment
(StudentID, SubjectID, Status)
VALUES
(1, 1, 'Enrolled');

INSERT INTO CourseManagement
(CourseID, UserID)
VALUES
(1, 3);

INSERT INTO Announcement
(UserID, Title, Message, Content, TargetRole)
VALUES
(1, 'Welcome to SIMS',
 'Welcome to the new academic semester.',
 'Welcome to the new academic semester.',
 'All');

INSERT INTO AcademicCalendar
(EventName, EventDate, Description, EventType, IsActive)
VALUES
('Semester Begins', '2026-07-01', 'First day of the semester.', 'Academic', 1);

SELECT * FROM Users;
SELECT * FROM Lecturer;
SELECT * FROM Student;
SELECT * FROM Course;
SELECT * FROM Subject;



