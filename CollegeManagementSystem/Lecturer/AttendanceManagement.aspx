<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="AttendanceManagement.aspx.cs"
Inherits="StudentManagementSystem.AttendanceManagement" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Attendance Management</title>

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

.container{

    width:90%;
    max-width:1100px;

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

.form-section{

    margin-bottom:25px;
}

label{

    font-weight:bold;
}

.dropdown,
.datebox{

    padding:10px;

    border:1px solid #ccc;

    border-radius:8px;

    width:300px;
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

.save-btn{

    background:#198754;

    color:white;

    border:none;

    padding:12px 25px;

    border-radius:8px;

    cursor:pointer;
}

.save-btn:hover{

    background:#157347;
}

.back-btn{

    background:#6c757d;

    color:white;

    border:none;

    padding:12px 25px;

    border-radius:8px;

    cursor:pointer;
}

.message{

    display:block;

    margin-top:15px;

    font-weight:bold;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container">

<div class="header">

<h2>📝 Attendance Management</h2>

<p>Record student attendance for your course</p>

</div>

<div class="form-section">

<label>Course :</label>

<br /><br />

<asp:DropDownList
ID="ddlCourse"
runat="server"
CssClass="dropdown"
AutoPostBack="true"
OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged">
</asp:DropDownList>

</div>

<div class="form-section">

<label>Date :</label>

<br /><br />

<asp:TextBox
ID="txtDate"
runat="server"
CssClass="datebox"
TextMode="Date"
AutoPostBack="true"
OnTextChanged="txtDate_TextChanged">
</asp:TextBox>

</div>

<asp:GridView
    ID="gvStudents"
    runat="server"
    CssClass="gridview"
    AutoGenerateColumns="False"
    OnRowDataBound="gvStudents_RowDataBound">

    <Columns>

        <asp:BoundField
            DataField="StudentID"
            HeaderText="Student ID"/>

        <asp:BoundField
            DataField="StudentName"
            HeaderText="Student Name"/>

        <asp:TemplateField HeaderText="Attendance Status">

            <ItemTemplate>

                <asp:DropDownList
                    ID="ddlStatus"
                    runat="server">

                    <asp:ListItem Value="Present">
                        Present
                    </asp:ListItem>

                    <asp:ListItem Value="Absent">
                        Absent
                    </asp:ListItem>

                </asp:DropDownList>

            </ItemTemplate>

        </asp:TemplateField>

    </Columns>

</asp:GridView>

<br />

<asp:Button
ID="btnSave"
runat="server"
Text="Save Attendance"
CssClass="save-btn"
OnClick="btnSave_Click"/>

&nbsp;

<asp:Button
ID="btnBack"
runat="server"
Text="Back"
CssClass="back-btn"
PostBackUrl="~/Lecturer/LecturerDashboard.aspx"/>

<br /><br />

<asp:Label
ID="lblMessage"
runat="server"
CssClass="message">
</asp:Label>

</div>

</form>

</body>

</html>
