<%@ Page Title="Course Edit" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="CourseEdit.aspx.cs" Inherits="CollegeManagementSystem.HOP.CourseEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2><asp:Literal ID="litTitle" Text="Add Course" runat="server" /></h2>
    <div class="row">
        <div class="col-md-6">
            <div class="form-group"><label>Course Name</label><asp:TextBox ID="txtName" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><label>Course Code</label><asp:TextBox ID="txtCode" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><label>Credits</label><asp:TextBox ID="txtCredits" runat="server" CssClass="form-control" Text="3" /></div>
            <div class="form-group"><label>Description</label><asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" CssClass="form-control" Rows="3" /></div>
            <div class="form-group"><asp:CheckBox ID="chkActive" Text="Active" runat="server" Checked="true" /></div>
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:HyperLink NavigateUrl="Courses.aspx" Text="Cancel" CssClass="btn btn-secondary" runat="server" />
            <asp:Label ID="lblMessage" runat="server" CssClass="mt-2 d-block" />
        </div>
    </div>
</asp:Content>