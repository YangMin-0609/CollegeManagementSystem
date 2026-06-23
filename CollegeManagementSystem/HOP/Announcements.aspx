<%@ Page Title="Announcements" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Announcements.aspx.cs" Inherits="CollegeManagementSystem.HOP.Announcements" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Announcements</h2>
    <div class="row mb-3">
        <div class="col-md-12">
            <asp:Panel runat="server" CssClass="card p-3">
                <div class="form-group"><label>Title</label><asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" /></div>
                <div class="form-group"><label>Content</label><asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" /></div>
                <div class="form-group"><label>Target Role</label><asp:DropDownList ID="ddlTargetRole" runat="server" CssClass="form-control"><asp:ListItem Text="All" Value="All" /><asp:ListItem Text="Lecturer" Value="Lecturer" /><asp:ListItem Text="Student" Value="Student" /></asp:DropDownList></div>
                <asp:Button ID="btnPost" runat="server" Text="Post Announcement" CssClass="btn btn-primary" OnClick="btnPost_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="mt-2 d-block" />
            </asp:Panel>
        </div>
    </div>
    <asp:GridView ID="gvAnnouncements" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="AnnouncementID"
        OnRowDeleting="gvAnnouncements_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Title" HeaderText="Title" />
            <asp:BoundField DataField="Content" HeaderText="Content" />
            <asp:BoundField DataField="TargetRole" HeaderText="Target" />
            <asp:BoundField DataField="PostedDate" HeaderText="Posted" DataFormatString="{0:g}" />
            <asp:BoundField DataField="ExpiryDate" HeaderText="Expiry" DataFormatString="{0:d}" />
            <asp:CommandField ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>