<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="AssignedCourses.aspx.cs"
    Inherits="StudentManagementSystem.AssignedCourses" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <title>Assigned Courses</title>

    <style>

        *{
            margin:0;
            padding:0;
            box-sizing:border-box;
        }

        body{

            font-family:'Segoe UI',Arial;

            background:#f4f6f9;
        }

        .container{

            width:90%;

            max-width:1100px;

            margin:40px auto;

            background:white;

            padding:30px;

            border-radius:15px;

            box-shadow:0 0 20px rgba(0,0,0,0.1);
        }

        .header{

            text-align:center;

            margin-bottom:30px;
        }

        .header h2{

            color:#0d6efd;

            margin-bottom:10px;
        }

        .header p{

            color:gray;
        }

        .gridview{

            width:100%;

            border-collapse:collapse;
        }

        .gridview th{

            background:#0d6efd;

            color:white;

            padding:12px;

            text-align:center;
        }

        .gridview td{

            padding:12px;

            text-align:center;

            border-bottom:1px solid #ddd;
        }

        .gridview tr:hover{

            background:#f8f9fa;
        }

        .back-btn{

            margin-top:25px;

            width:220px;

            height:45px;

            border:none;

            border-radius:8px;

            background:#6c757d;

            color:white;

            cursor:pointer;

            font-size:15px;
        }

        .back-btn:hover{

            background:#5c636a;
        }

        .button-area{

            text-align:center;
        }

        a{

            color:#0d6efd;

            font-weight:bold;

            text-decoration:none;
        }

        a:hover{

            text-decoration:underline;
        }

    </style>

    <link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container">

    <div class="header">

        <h2>📚 My Assigned Courses</h2>

        <p>View all courses assigned to you and registered students.</p>

    </div>

    <asp:GridView
        ID="gvCourses"
        runat="server"
        AutoGenerateColumns="False"
        CssClass="gridview"
        Width="100%">

        <Columns>

            <asp:BoundField
                DataField="CourseCode"
                HeaderText="Course Code" />

            <asp:BoundField
                DataField="CourseName"
                HeaderText="Course Name" />

            <asp:BoundField
                DataField="Semester"
                HeaderText="Semester" />

            <asp:HyperLinkField
                HeaderText="Registered Students"
                Text="View Students"
                DataNavigateUrlFields="CourseID"
                DataNavigateUrlFormatString="ViewStudents.aspx?CourseID={0}" />

        </Columns>

    </asp:GridView>

    <div class="button-area">

        <asp:Button
            ID="btnBack"
            runat="server"
            Text="← Back to Dashboard"
            CssClass="back-btn"
            OnClick="btnBack_Click" />

    </div>

</div>

</form>

</body>

</html>
