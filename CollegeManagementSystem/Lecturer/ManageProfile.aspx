<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="ManageProfile.aspx.cs"
Inherits="StudentManagementSystem.ManageProfile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Manage Profile</title>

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

    width:700px;

    margin:40px auto;

    background:white;

    border-radius:15px;

    padding:35px;

    box-shadow:0 0 20px rgba(0,0,0,0.1);
}

.profile-header{

    text-align:center;

    margin-bottom:30px;
}

.profile-icon{

    width:80px;

    height:80px;

    background:#0d6efd;

    color:white;

    border-radius:50%;

    line-height:80px;

    font-size:35px;

    margin:0 auto 15px auto;
}

.profile-header h2{

    color:#0d6efd;
}

.form-group{

    margin-bottom:18px;
}

.form-group label{

    display:block;

    margin-bottom:6px;

    font-weight:600;
}

.textbox{

    width:100%;

    padding:12px;

    border:1px solid #ccc;

    border-radius:8px;

    font-size:15px;
}

.textbox:focus{

    outline:none;

    border-color:#0d6efd;
}

.btn-update{

    width:100%;

    height:50px;

    border:none;

    border-radius:8px;

    background:#0d6efd;

    color:white;

    font-size:16px;

    cursor:pointer;

    transition:0.3s;
}

.btn-update:hover{

    background:#0b5ed7;
}

.message{

    display:block;

    text-align:center;

    margin-top:15px;

    font-weight:bold;
}

.back-btn{

    margin-top:20px;

    width:100%;

    height:45px;

    border:none;

    border-radius:8px;

    background:#6c757d;

    color:white;

    cursor:pointer;
}

.back-btn:hover{

    background:#5c636a;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container narrow-container">

    <div class="profile-header">

        <div class="profile-icon">
            👨‍🏫
        </div>

        <h2>Manage Profile</h2>

        <p>Update your personal information</p>

    </div>

    <div class="form-group">

        <label>Full Name</label>

        <asp:TextBox
            ID="txtName"
            runat="server"
            CssClass="textbox">
        </asp:TextBox>

    </div>

    <div class="form-group">

        <label>Email Address</label>

        <asp:TextBox
            ID="txtEmail"
            runat="server"
            CssClass="textbox">
        </asp:TextBox>

    </div>

    <div class="form-group">

        <label>Phone Number</label>

        <asp:TextBox
            ID="txtPhone"
            runat="server"
            CssClass="textbox">
        </asp:TextBox>

    </div>

    <div class="form-group">

        <label>Department</label>

        <asp:TextBox
            ID="txtDept"
            runat="server"
            CssClass="textbox">
        </asp:TextBox>

    </div>

    <div class="form-group">

        <label>Office Room</label>

        <asp:TextBox
            ID="txtOffice"
            runat="server"
            CssClass="textbox">
        </asp:TextBox>

    </div>

    <asp:Button
        ID="btnUpdate"
        runat="server"
        Text="Save Changes"
        CssClass="btn-update"
        OnClick="btnUpdate_Click" />

    <asp:Label
        ID="lblMsg"
        runat="server"
        CssClass="message">
    </asp:Label>

    <asp:Button
        ID="btnBack"
        runat="server"
        Text="Back to Dashboard"
        CssClass="back-btn"
PostBackUrl="~/Lecturer/LecturerDashboard.aspx" />

</div>

</form>

</body>

</html>
