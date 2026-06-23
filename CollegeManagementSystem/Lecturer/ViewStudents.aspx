<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ViewStudents.aspx.cs"
    Inherits="StudentManagementSystem.ViewStudents" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Registered Students</title>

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

.button-area{

    text-align:center;

    margin-top:25px;
}

.back-btn{

    width:220px;

    height:45px;

    border:none;

    border-radius:8px;

    background:#6c757d;

    color:white;

    font-size:15px;

    cursor:pointer;
}

.back-btn:hover{

    background:#5c636a;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container">

    <div class="header">

        <h2>👨‍🎓 Registered Students</h2>

        <p>Students enrolled in this course</p>

    </div>

    <asp:GridView
        ID="gvStudents"
        runat="server"
        AutoGenerateColumns="False"
        CssClass="gridview"
        Width="100%">

        <Columns>

            <asp:BoundField
                DataField="StudentID"
                HeaderText="Student ID" />

            <asp:BoundField
                DataField="StudentName"
                HeaderText="Student Name" />

            <asp:BoundField
                DataField="Email"
                HeaderText="Email Address" />

            <asp:BoundField
                DataField="ProgrammeName"
                HeaderText="Course / Programme" />

        </Columns>

    </asp:GridView>

    <div class="button-area">

        <asp:Button
            ID="btnBack"
            runat="server"
            Text="← Back to Courses"
            CssClass="back-btn"
            OnClick="btnBack_Click" />

    </div>

</div>

</form>

</body>

</html>
