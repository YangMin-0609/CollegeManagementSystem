<%@ Page Title="Courses" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="CollegeManagementSystem.HOP.Courses" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Courses</h2>
    <asp:HyperLink NavigateUrl="CourseEdit.aspx" Text="Add New Course" CssClass="btn btn-success mb-2" runat="server" />
    <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="CourseID"
        OnRowDeleting="gvCourses_RowDeleting" OnRowEditing="gvCourses_RowEditing">
        <Columns>
            <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
            <asp:BoundField DataField="Course_Code" HeaderText="Code" />
            <asp:BoundField DataField="Credits" HeaderText="Credits" />
            <asp:BoundField DataField="IsActive" HeaderText="Active" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>