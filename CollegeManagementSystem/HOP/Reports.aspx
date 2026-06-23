<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Master/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="CollegeManagementSystem.HOP.Reports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<h4 class="mb-4">Institutional Reports</h4>

<div class="card p-3 mb-4">
    <h6>Filters</h6>
    <div class="row g-2 align-items-end">
        <div class="col-md-3">
            <label>From Date</label>
            <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
        </div>
        <div class="col-md-3">
            <label>To Date</label>
            <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
        </div>
        <div class="col-md-3">
            <label>Semester</label>
            <asp:DropDownList ID="ddlSemester" runat="server" CssClass="form-select">
                <asp:ListItem Value="0">All Semesters</asp:ListItem>
                <asp:ListItem Value="1">Semester 1</asp:ListItem>
                <asp:ListItem Value="2">Semester 2</asp:ListItem>
                <asp:ListItem Value="3">Semester 3</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary w-100" OnClick="btnFilter_Click" />
        </div>
    </div>
</div>

<div class="card p-3 mb-4">
    <div class="d-flex justify-content-between align-items-center mb-2">
        <h6 class="mb-0">Student Enrolment Report</h6>
        <asp:LinkButton ID="btnExportEnrolment" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportEnrolment_Click"><i class="fas fa-file-csv me-1"></i>CSV</asp:LinkButton>
        <asp:LinkButton ID="btnExportEnrolmentExcel" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportEnrolmentExcel_Click"><i class="fas fa-file-excel me-1"></i>Excel</asp:LinkButton>
        <asp:LinkButton ID="btnExportEnrolmentPdf" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportEnrolmentPdf_Click"><i class="fas fa-file-pdf me-1"></i>PDF</asp:LinkButton>
    </div>
    <asp:GridView ID="gvEnrolment" runat="server" CssClass="table table-hover mb-0" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Student_Name" HeaderText="Name" />
            <asp:BoundField DataField="Student_Email" HeaderText="Email" />
            <asp:BoundField DataField="Student_EnrolmentYear" HeaderText="Enrolment Year" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
        </Columns>
        <EmptyDataTemplate>No records found for the selected filter.</EmptyDataTemplate>
    </asp:GridView>
</div>

<div class="card p-3 mb-4">
    <div class="d-flex justify-content-between align-items-center mb-2">
        <h6 class="mb-0">Student Performance Report</h6>
        <asp:LinkButton ID="btnExportPerf" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportPerf_Click"><i class="fas fa-file-csv me-1"></i>CSV</asp:LinkButton>
        <asp:LinkButton ID="btnExportPerfExcel" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportPerfExcel_Click"><i class="fas fa-file-excel me-1"></i>Excel</asp:LinkButton>
        <asp:LinkButton ID="btnExportPerfPdf" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportPerfPdf_Click"><i class="fas fa-file-pdf me-1"></i>PDF</asp:LinkButton>
    </div>
    <asp:GridView ID="gvLowPerf" runat="server" CssClass="table table-hover mb-0" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Student_Name" HeaderText="Student" />
            <asp:BoundField DataField="Course_Name" HeaderText="Course" />
            <asp:BoundField DataField="CGPA" HeaderText="CGPA" />
        </Columns>
        <EmptyDataTemplate>No low performers found.</EmptyDataTemplate>
    </asp:GridView>
</div>

<div class="card p-3">
    <div class="d-flex justify-content-between align-items-center mb-2">
        <h6 class="mb-0">Attendance Summary Report</h6>
        <asp:LinkButton ID="btnExportAttendance" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportAttendance_Click"><i class="fas fa-file-csv me-1"></i>CSV</asp:LinkButton>
        <asp:LinkButton ID="btnExportAttendanceExcel" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportAttendanceExcel_Click"><i class="fas fa-file-excel me-1"></i>Excel</asp:LinkButton>
        <asp:LinkButton ID="btnExportAttendancePdf" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnExportAttendancePdf_Click"><i class="fas fa-file-pdf me-1"></i>PDF</asp:LinkButton>
    </div>
    <asp:GridView ID="gvAttendanceSummary" runat="server" CssClass="table table-hover mb-0" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Student_Name" HeaderText="Student" />
            <asp:BoundField DataField="TotalDays" HeaderText="Total Days" />
            <asp:BoundField DataField="PresentDays" HeaderText="Present Days" />
            <asp:BoundField DataField="AttendanceRate" HeaderText="Attendance Rate (%)" />
        </Columns>
        <EmptyDataTemplate>No attendance records found for the selected filter.</EmptyDataTemplate>
    </asp:GridView>
</div>
</asp:Content>
