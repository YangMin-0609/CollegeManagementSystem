<%@ Page Title="Subject Edit" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="SubjectEdit.aspx.cs" Inherits="CollegeManagementSystem.HOP.SubjectEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2><asp:Literal ID="litTitle" Text="Add Subject" runat="server" /></h2>
    <div class="row">
        <div class="col-md-6">
            <div class="form-group">
                <label>Subject Name</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Subject Code</label>
                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Credits</label>
                <asp:TextBox ID="txtCredits" runat="server" CssClass="form-control" Text="3" />
            </div>
            <div class="form-group">
                <label>Semester</label>
                <asp:TextBox ID="txtSemester" runat="server" CssClass="form-control" Text="1" />
            </div>
            <div class="form-group">
                <label>Year</label>
                <asp:TextBox ID="txtYear" runat="server" CssClass="form-control" Text="2024" />
            </div>
            <div class="form-group">
                <label>Course</label>
                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label>Lecturer</label>
                <asp:DropDownList ID="ddlLecturer" runat="server" CssClass="form-control" />
            </div>
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:HyperLink NavigateUrl="Subjects.aspx" Text="Cancel" CssClass="btn btn-secondary" runat="server" />
            <asp:Label ID="lblMessage" runat="server" CssClass="mt-2 d-block" ForeColor="Red" />
        </div>
    </div>
</asp:Content>