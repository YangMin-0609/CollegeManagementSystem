<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="LecturerLogin.aspx.cs"
    Inherits="StudentManagementSystem.LecturerLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <title>Lecturer Login</title>

    <style>

        *{
            margin:0;
            padding:0;
            box-sizing:border-box;
        }

        body{

            font-family:'Segoe UI',Arial;

            background:linear-gradient(135deg,#0d6efd,#4f46e5);

            height:100vh;

            display:flex;

            justify-content:center;

            align-items:center;
        }

        .login-container{

            width:420px;

            background:white;

            padding:40px;

            border-radius:15px;

            box-shadow:0 10px 30px rgba(0,0,0,0.2);
        }

        .title{

            text-align:center;

            margin-bottom:30px;
        }

        .title h1{

            color:#0d6efd;

            margin-bottom:10px;
        }

        .title p{

            color:gray;
        }

        .input-group{

            margin-bottom:20px;
        }

        .input-group label{

            display:block;

            margin-bottom:6px;

            font-weight:bold;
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

        .btn-login{

            width:100%;

            padding:12px;

            background:#0d6efd;

            color:white;

            border:none;

            border-radius:8px;

            font-size:16px;

            cursor:pointer;

            transition:0.3s;
        }

        .btn-login:hover{

            background:#0b5ed7;
        }

        .message{

            display:block;

            text-align:center;

            margin-top:15px;

            color:red;

            font-weight:bold;
        }

        .footer{

            text-align:center;

            margin-top:25px;

            color:gray;

            font-size:13px;
        }

    </style>

    <link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

    <div class="login-container">

        <div class="title">

            <h1>Lecturer Login</h1>

            <p>Student Management System</p>

        </div>

        <div class="input-group">

            <label>Email Address</label>

            <asp:TextBox
                ID="txtEmail"
                runat="server"
                CssClass="textbox"
                placeholder="Enter your email">
            </asp:TextBox>

        </div>

        <div class="input-group">

            <label>Password</label>

            <asp:TextBox
                ID="txtPassword"
                runat="server"
                CssClass="textbox"
                TextMode="Password"
                placeholder="Enter your password">
            </asp:TextBox>

        </div>

        <asp:Button
            ID="btnLogin"
            runat="server"
            Text="Sign In"
            CssClass="btn-login"
            OnClick="btnLogin_Click" />

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="message">
        </asp:Label>

        <div class="footer">

            Lecturer Portal © 2026

        </div>

    </div>

</form>

</body>

</html>
