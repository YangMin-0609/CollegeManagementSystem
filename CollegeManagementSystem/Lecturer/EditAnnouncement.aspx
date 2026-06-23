<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="EditAnnouncement.aspx.cs"
Inherits="StudentManagementSystem.EditAnnouncement" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Edit Announcement</title>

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
}

.input{

    width:100%;

    padding:12px;

    margin-top:5px;

    margin-bottom:15px;
}

.btn{

    background:#0d6efd;

    color:white;

    border:none;

    padding:12px 20px;

    border-radius:8px;

    cursor:pointer;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container narrow-container">

<h2>
✏ Edit Announcement
</h2>

Title

<asp:TextBox
ID="txtTitle"
runat="server"
CssClass="input">
</asp:TextBox>

Message

<asp:TextBox
ID="txtMessage"
runat="server"
CssClass="input"
TextMode="MultiLine"
Rows="8">
</asp:TextBox>

<asp:Button
ID="btnUpdate"
runat="server"
Text="Save Changes"
CssClass="btn"
OnClick="btnUpdate_Click" />

</div>

</form>

</body>

</html>
