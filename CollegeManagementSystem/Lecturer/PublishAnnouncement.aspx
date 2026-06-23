<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="PublishAnnouncement.aspx.cs"
Inherits="StudentManagementSystem.PublishAnnouncement" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Publish Announcement</title>

<style>

body{
    font-family:'Segoe UI';
    background:#f4f6f9;
}

.container{
    width:800px;
    margin:40px auto;
    background:white;
    padding:30px;
    border-radius:15px;
    box-shadow:0 0 15px rgba(0,0,0,0.1);
}

h2{
    color:#0d6efd;
    margin-bottom:20px;
}

label{
    font-weight:600;
}

.input{
    width:100%;
    padding:12px;
    margin-top:5px;
    margin-bottom:15px;
    border:1px solid #ddd;
    border-radius:8px;
}

.btn{
    background:#0d6efd;
    color:white;
    border:none;
    padding:12px 20px;
    border-radius:8px;
    cursor:pointer;
}

.btn:hover{
    background:#0b5ed7;
}

.back-btn{
    display:inline-block;
    margin-left:10px;
    padding:12px 20px;
    background:#6c757d;
    color:white;
    text-decoration:none;
    border-radius:8px;
}

.message{
    color:green;
    font-weight:bold;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container narrow-container">

<h2>📨 Publish Announcement</h2>

<label>Course</label>

<asp:DropDownList
ID="ddlCourse"
runat="server"
CssClass="input">
</asp:DropDownList>

<label>Title</label>

<asp:TextBox
ID="txtTitle"
runat="server"
CssClass="input">
</asp:TextBox>

<label>Message</label>

<asp:TextBox
ID="txtMessage"
runat="server"
CssClass="input"
TextMode="MultiLine"
Rows="8">
</asp:TextBox>

<asp:Button
ID="btnPublish"
runat="server"
Text="Publish Announcement"
CssClass="btn"
OnClick="btnPublish_Click" />

<a href="Announcement.aspx"
class="back-btn">
Back </a>

<br /><br />

<asp:Label
ID="lblMsg"
runat="server"
CssClass="message">
</asp:Label>

</div>

</form>

</body>

</html>
