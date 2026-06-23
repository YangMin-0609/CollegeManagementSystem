<%@ Page Title="Academic Calendar" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Calendar.aspx.cs" Inherits="CollegeManagementSystem.HOP.Calendar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Academic Calendar</h2>
    <asp:HyperLink NavigateUrl="CalendarEdit.aspx" Text="Add Event" CssClass="btn btn-success mb-2" runat="server" />
    <asp:GridView ID="gvCalendar" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="CalendarID"
        OnRowDeleting="gvCalendar_RowDeleting" OnRowEditing="gvCalendar_RowEditing">
        <Columns>
            <asp:BoundField DataField="EventName" HeaderText="Event" />
            <asp:BoundField DataField="EventDate" HeaderText="Date" DataFormatString="{0:d}" />
            <asp:BoundField DataField="EventType" HeaderText="Type" />
            <asp:BoundField DataField="IsActive" HeaderText="Active" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>