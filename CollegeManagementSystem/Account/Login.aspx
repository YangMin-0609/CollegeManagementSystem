<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CollegeManagementSystem.Account.Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SIMS Login</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <style>
        *{margin:0;padding:0;box-sizing:border-box}
        body{min-height:100vh;display:flex;align-items:center;justify-content:center;padding:28px}
        .login-container{width:430px}
        .title{text-align:center;margin-bottom:28px}
        .title h1{margin-bottom:8px}
        .title p{color:#64748b}
        .role-list{display:flex;justify-content:center;gap:8px;margin-top:14px}
        .role-list span{padding:6px 10px;border-radius:999px;background:#eaf1ff;color:#2563eb;font-size:12px;font-weight:700}
        .input-group{margin-bottom:18px}
        .input-group label{display:block;margin-bottom:7px;font-weight:700}
        .textbox{width:100%;padding:12px}
        .btn-login{width:100%;padding:13px;color:white;font-size:15px;font-weight:800;cursor:pointer}
        .message{display:block;text-align:center;color:#dc2626;margin-top:14px;font-weight:700}
        .footer{text-align:center;color:#94a3b8;font-size:12px;margin-top:22px}
    </style>
    <link rel="stylesheet" href="../Content/LecturerPortal.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <div class="title">
                <h1>Student Information Management System</h1>
                <p>Sign in to continue to your portal</p>
                <div class="role-list"><span>HOP</span><span>Lecturer</span><span>Student</span></div>
            </div>
            <div class="input-group">
                <label>Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="textbox" placeholder="Enter your email" />
            </div>
            <div class="input-group">
                <label>Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="textbox" TextMode="Password" placeholder="Enter your password" />
            </div>
            <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn-login" OnClick="btnLogin_Click" />
            <asp:Label ID="lblError" runat="server" CssClass="message" Visible="false" />
            <div class="footer">SIMS Academic Portal © 2026</div>
        </div>
    </form>
</body>
</html>
