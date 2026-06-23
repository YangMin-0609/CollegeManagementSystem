<%@ Page Title="Enrolments" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Enrolments.aspx.cs" Inherits="CollegeManagementSystem.HOP.Enrolments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Student Enrolments</h2>
    <div class="row mb-3">
        <div class="col-md-4">
            <label>Student</label>
            <asp:DropDownList ID="ddlStudent" runat="server" CssClass="form-control" />
        </div>
        <div class="col-md-4">
            <label>Subject</label>
            <asp:DropDownList ID="ddlSubject" runat="server" CssClass="form-control" />
        </div>
        <div class="col-md-4">
            <label>&nbsp;</label>
            <asp:Button ID="btnEnrol" runat="server" Text="Enrol Student" CssClass="btn btn-primary form-control" OnClick="btnEnrol_Click" />
        </div>
    </div>
    <asp:GridView ID="gvEnrolments" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="EnrollmentID"
        OnRowDeleting="gvEnrolments_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Student_Name" HeaderText="Student" />
            <asp:BoundField DataField="Subject_Name" HeaderText="Subject" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:BoundField DataField="EnrollmentDate" HeaderText="Enrolled On" DataFormatString="{0:d}" />
            <asp:BoundField DataField="DroppedDate" HeaderText="Dropped On" DataFormatString="{0:d}" />
            <asp:CommandField ShowDeleteButton="True" DeleteText="Drop" />
        </Columns>
    </asp:GridView>
</asp:Content>