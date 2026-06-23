<%@ Page Title="Subjects" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Subjects.aspx.cs" Inherits="CollegeManagementSystem.HOP.Subjects" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Subjects</h2>
    <asp:HyperLink NavigateUrl="SubjectEdit.aspx" Text="Add New Subject" CssClass="btn btn-success mb-2" runat="server" />
    <asp:GridView ID="gvSubjects" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="SubjectID"
        OnRowDeleting="gvSubjects_RowDeleting" OnRowEditing="gvSubjects_RowEditing">
        <Columns>
            <asp:BoundField DataField="Subject_Name" HeaderText="Subject Name" />
            <asp:BoundField DataField="Subject_Code" HeaderText="Code" />
            <asp:BoundField DataField="Credits" HeaderText="Credits" />
            <asp:BoundField DataField="Semester" HeaderText="Semester" />
            <asp:BoundField DataField="Year" HeaderText="Year" />
            <asp:BoundField DataField="Course_Name" HeaderText="Course" />
            <asp:BoundField DataField="Lecturer_Name" HeaderText="Lecturer" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>