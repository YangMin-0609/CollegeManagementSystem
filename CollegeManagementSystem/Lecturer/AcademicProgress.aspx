<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="AcademicProgress.aspx.cs"
Inherits="StudentManagementSystem.AcademicProgress" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Academic Progress</title>

<style>

body{
    font-family:'Segoe UI',Arial;
    background:#f4f6f9;
}

.container{
    width:90%;
    max-width:1200px;
    margin:40px auto;
    background:white;
    padding:30px;
    border-radius:15px;
    box-shadow:0 0 20px rgba(0,0,0,0.1);
}

.header{
    text-align:center;
    margin-bottom:30px;
}

.header h2{
    color:#0d6efd;
}

.summary{
    display:flex;
    gap:20px;
    margin-bottom:25px;
}

.card{
    flex:1;
    background:#f8f9fa;
    padding:20px;
    border-radius:10px;
    text-align:center;
}

.card h3{
    color:#0d6efd;
}

.dropdown{
    padding:10px;
    width:300px;
    border-radius:8px;
}

.gridview{
    width:100%;
    border-collapse:collapse;
}

.gridview th{
    background:#0d6efd;
    color:white;
    padding:12px;
}

.gridview td{
    padding:12px;
    text-align:center;
    border-bottom:1px solid #ddd;
}

.gridview tr:hover{
    background:#f8f9fa;
}

.back-btn{
    background:#6c757d;
    color:white;
    border:none;
    padding:12px 25px;
    border-radius:8px;
    cursor:pointer;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container">
    
<div class="header">

<h2>📈 Academic Progress Monitoring</h2>

<p>Monitor student performance and attendance</p>

</div>

Course :

<br /><br />

<asp:DropDownList
ID="ddlCourse"
runat="server"
CssClass="dropdown"
AutoPostBack="true"
OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged">
</asp:DropDownList>

<br /><br />

<div class="summary">

<div class="card">
<h3>Total Students</h3>
<asp:Label ID="lblTotalStudents" runat="server"></asp:Label>
</div>

<div class="card">
<h3>Low Attendance</h3>
<asp:Label ID="lblLowAttendance" runat="server"></asp:Label>
</div>

<div class="card">
<h3>Low Marks</h3>
<asp:Label ID="lblLowMarks" runat="server"></asp:Label>
</div>

<div class="card">
<h3>At Risk</h3>
<asp:Label ID="lblAtRisk" runat="server"></asp:Label>
</div>

</div>

<asp:GridView
ID="gvProgress"
runat="server"
CssClass="gridview"
AutoGenerateColumns="False"
OnRowDataBound="gvProgress_RowDataBound">

<Columns>

<asp:BoundField
DataField="StudentID"
HeaderText="Student ID" />

<asp:BoundField
DataField="StudentName"
HeaderText="Student Name" />

<asp:BoundField
DataField="AttendanceRate"
HeaderText="Attendance %" />

<asp:BoundField
DataField="TotalMark"
HeaderText="Total Mark" />

<asp:BoundField
DataField="Grade"
HeaderText="Grade" />

<asp:BoundField
DataField="Status"
HeaderText="Status" />

</Columns>

</asp:GridView>

<br />

<asp:Button
ID="btnBack"
runat="server"
Text="Back"
CssClass="back-btn"
PostBackUrl="~/Lecturer/LecturerDashboard.aspx"/>

</div>

</form>

</body>

</html>
