<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="AssessmentManagement.aspx.cs"
Inherits="StudentManagementSystem.AssessmentManagement" %>

<!DOCTYPE html>

<html>
<head runat="server">

<title>Assessment Management</title>

<style>

body{
    font-family:Segoe UI;
    background:#f4f6f9;
}

.container{
    width:90%;
    max-width:1200px;
    margin:30px auto;
    background:white;
    padding:25px;
    border-radius:10px;
    box-shadow:0 0 15px rgba(0,0,0,0.1);
}

h2{
    text-align:center;
    color:#0d6efd;
}

.dropdown{
    padding:10px;
    width:300px;
}

.gridview{
    width:100%;
    border-collapse:collapse;
}

.gridview th{
    background:#0d6efd;
    color:white;
    padding:10px;
}

.gridview td{
    padding:10px;
    border:1px solid #ddd;
    text-align:center;
}

.mark-box{
    width:70px;
    text-align:center;
}

.btn{
    padding:10px 20px;
    border:none;
    border-radius:5px;
    color:white;
    cursor:pointer;
}

.save{
    background:#ffc107;
}

.publish{
    background:#198754;
}

.back{
    background:#6c757d;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container">

<h2>Assessment Management</h2>

<br />

Course :

<asp:DropDownList
ID="ddlCourse"
runat="server"
CssClass="dropdown"
AutoPostBack="true"
OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged">
</asp:DropDownList>

<br /><br />

<asp:GridView
ID="gvStudents"
runat="server"
CssClass="gridview"
AutoGenerateColumns="False">

<Columns>

<asp:BoundField
DataField="StudentID"
HeaderText="Student ID" />

<asp:BoundField
DataField="StudentName"
HeaderText="Student Name" />

<asp:TemplateField HeaderText="Coursework (50%)">
<ItemTemplate>

<asp:TextBox
ID="txtCoursework"
runat="server"
CssClass="mark-box"
Text='<%# Eval("CourseworkMark") %>'>
</asp:TextBox>

</ItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Final Exam (50%)">
<ItemTemplate>

<asp:TextBox
ID="txtFinal"
runat="server"
CssClass="mark-box"
Text='<%# Eval("FinalExamMark") %>'>
</asp:TextBox>

</ItemTemplate>
</asp:TemplateField>

<asp:BoundField
DataField="TotalMark"
HeaderText="Total" />

<asp:BoundField
DataField="Grade"
HeaderText="Grade" />

</Columns>

</asp:GridView>

<br />

<asp:Button
ID="btnSaveDraft"
runat="server"
Text="Save Draft"
CssClass="btn save"
OnClick="btnSaveDraft_Click" />

&nbsp;

<asp:Button
ID="btnPublish"
runat="server"
Text="Publish Grades"
CssClass="btn publish"
OnClick="btnPublish_Click" />

&nbsp;

<asp:Button
ID="btnBack"
runat="server"
Text="Back"
CssClass="btn back"
PostBackUrl="~/Lecturer/LecturerDashboard.aspx" />

<br /><br />

<asp:Label
ID="lblMessage"
runat="server">
</asp:Label>

</div>

</form>

</body>
</html>
