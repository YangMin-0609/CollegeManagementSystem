<%@ Page Title="Calendar Event" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="CalendarEdit.aspx.cs" Inherits="CollegeManagementSystem.HOP.CalendarEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2><asp:Literal ID="litTitle" Text="Add Event" runat="server" /></h2>
    <div class="row">
        <div class="col-md-6">
            <div class="form-group"><label>Event Name</label><asp:TextBox ID="txtName" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><label>Event Date</label><asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" /></div>
            <div class="form-group"><label>Description</label><asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" /></div>
            <div class="form-group"><label>Event Type</label><asp:TextBox ID="txtType" runat="server" CssClass="form-control" /></div>
            <div class="form-group"><asp:CheckBox ID="chkActive" Text="Active" runat="server" Checked="true" /></div>
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:HyperLink NavigateUrl="Calendar.aspx" Text="Cancel" CssClass="btn btn-secondary" runat="server" />
            <asp:Label ID="lblMessage" runat="server" CssClass="mt-2 d-block" />
        </div>
    </div>
</asp:Content>