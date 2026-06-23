<%@ Page Title="Register Student" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="RegisterStudent.aspx.cs" Inherits="CollegeManagementSystem.HOP.RegisterStudent" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Register Student</h2>
    <div class="row">
        <div class="col-md-6">
            <div class="form-group"><label>Full Name</label><asp:TextBox ID="txtName" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><label>Date of Birth</label><asp:TextBox ID="txtDOB" runat="server" CssClass="form-control" TextMode="Date" /></div>
            <div class="form-group"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><label>Phone Number</label><asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><label>Enrolment Year</label><asp:TextBox ID="txtEnrolYear" runat="server" CssClass="form-control" TextMode="Date" /></div>
            <div class="form-group"><label>Password</label><asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" /></div>
            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary" OnClick="btnRegister_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="mt-2 d-block" />
        </div>
    </div>
</asp:Content>