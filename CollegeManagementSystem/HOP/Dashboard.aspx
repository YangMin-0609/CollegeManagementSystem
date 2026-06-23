<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="CollegeManagementSystem.HOP.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Welcome, Head of Programme</h2>
    <div class="row">
        <div class="col-md-3"><div class="card text-white bg-primary"><div class="card-body"><h5>Total Students</h5><p class="display-4"><asp:Label ID="lblStudents" runat="server" /></p></div></div></div>
        <div class="col-md-3"><div class="card text-white bg-success"><div class="card-body"><h5>Total Lecturers</h5><p class="display-4"><asp:Label ID="lblLecturers" runat="server" /></p></div></div></div>
        <div class="col-md-3"><div class="card text-white bg-info"><div class="card-body"><h5>Courses</h5><p class="display-4"><asp:Label ID="lblCourses" runat="server" /></p></div></div></div>
        <div class="col-md-3"><div class="card text-white bg-warning"><div class="card-body"><h5>Enrolments (This Year)</h5><p class="display-4"><asp:Label ID="lblEnrolments" runat="server" /></p></div></div></div>
    </div>
</asp:Content>