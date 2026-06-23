<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="LecturerDashboard.aspx.cs"
Inherits="StudentManagementSystem.LecturerDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Lecturer Dashboard</title>

<style>

*{
    margin:0;
    padding:0;
    box-sizing:border-box;
}

body{
    font-family:'Segoe UI',Arial;
    background:#f4f6f9;
}

/* NAVBAR */

.navbar{
    position:fixed;
    top:0;
    left:0;
    width:100%;
    background:#0d6efd;
    box-shadow:0 2px 8px rgba(0,0,0,0.1);
    z-index:1000;
}

.navbar a{
    float:left;
    color:white;
    text-decoration:none;
    padding:18px 22px;
    font-weight:600;
    transition:0.3s;
}

.navbar a:hover{
    background:#084298;
}

.logout-link{
    float:right !important;
    background:#dc3545;
}

.logout-link:hover{
    background:#bb2d3b !important;
}

/* CONTENT */

.container{

    width:1000px;

    margin:100px auto 40px auto;

    background:white;

    padding:40px;

    border-radius:15px;

    box-shadow:0 0 20px rgba(0,0,0,0.08);
}

.header{

    text-align:center;

    margin-bottom:40px;
}

.header h1{

    color:#0d6efd;

    margin-bottom:10px;
}

.header h3{

    color:#666;
}

/* GRID */

.menu-grid{

    display:grid;

    grid-template-columns:1fr 1fr;

    gap:20px;
}

.menu-btn{

    height:110px;

    border:none;

    border-radius:12px;

    background:#0d6efd;

    color:white;

    font-size:20px;

    font-weight:bold;

    cursor:pointer;

    transition:0.3s;
}

.menu-btn:hover{

    transform:translateY(-5px);

    background:#0b5ed7;
}

/* LOGOUT BUTTON */

.logout-section{

    text-align:center;

    margin-top:30px;
}

.logout-btn{

    width:220px;

    height:50px;

    border:none;

    border-radius:10px;

    background:#dc3545;

    color:white;

    font-size:18px;

    cursor:pointer;
}

.logout-btn:hover{

    background:#bb2d3b;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="navbar">


<a href="LecturerDashboard.aspx">Dashboard</a>

<a href="ManageProfile.aspx">Profile</a>

<a href="AssignedCourses.aspx">Courses</a>

<a href="AttendanceManagement.aspx">Attendance</a>

<a href="AssessmentManagement.aspx">Grades</a>

<a href="AcademicProgress.aspx">Progress</a>

<a href="Announcement.aspx">Announcements</a>

<a href="../Account/Login.aspx?logout=1" class="logout-link">
    Logout
</a>


</div>

<div class="container">


<div class="header">

    <h1>Student Information Management System</h1>

    <h3>

        Welcome,

        <asp:Label
            ID="lblName"
            runat="server">
        </asp:Label>

    </h3>

</div>

<div class="menu-grid">

    <asp:Button
        ID="btnProfile"
        runat="server"
        Text="👤 Manage Profile"
        CssClass="menu-btn"
        OnClick="btnProfile_Click" />

    <asp:Button
        ID="btnCourses"
        runat="server"
        Text="📚 Assigned Courses"
        CssClass="menu-btn"
        OnClick="btnCourses_Click" />

    <asp:Button
        ID="btnAttendance"
        runat="server"
        Text="📝 Attendance Management"
        CssClass="menu-btn"
        OnClick="btnAttendance_Click" />

    <asp:Button
        ID="btnAssessment"
        runat="server"
        Text="📊 Assessment & Grades"
        CssClass="menu-btn"
        OnClick="btnAssessment_Click" />

    <asp:Button
        ID="btnProgress"
        runat="server"
        Text="📈 Academic Progress"
        CssClass="menu-btn"
        OnClick="btnProgress_Click" />

    <asp:Button
        ID="btnAnnouncement"
        runat="server"
        Text="📢 Announcements"
        CssClass="menu-btn"
        OnClick="btnAnnouncement_Click" />


</div>

<div class="logout-section">

    <asp:Button
        ID="btnLogout"
        runat="server"
        Text="Logout"
        CssClass="logout-btn"
        OnClick="btnLogout_Click" />

</div>


</div>

</form>

</body>

</html>
