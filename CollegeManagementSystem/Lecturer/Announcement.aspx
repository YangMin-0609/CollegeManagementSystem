<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="Announcement.aspx.cs"
Inherits="StudentManagementSystem.Announcement" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

<title>Announcement History</title>

<style>

body{
    font-family:'Segoe UI';
    background:#f4f6f9;
    margin:0;
}

.container{
    width:90%;
    margin:30px auto;
}

.page-title{
    color:#0d6efd;
    margin-bottom:25px;
}

.post-card{

    background:white;

    border-radius:12px;

    padding:20px;

    margin-bottom:20px;

    box-shadow:0 2px 10px rgba(0,0,0,0.08);
}

.post-title{

    font-size:22px;

    font-weight:bold;

    color:#212529;

    margin-bottom:10px;
}

.post-course{

    color:#0d6efd;

    font-weight:600;

    margin-bottom:10px;
}

.post-date{

    color:gray;

    font-size:14px;

    margin-bottom:15px;
}

.post-message{

    line-height:1.6;

    color:#444;

    margin-bottom:20px;
}

.action-btn{

    padding:10px 18px;

    border:none;

    border-radius:8px;

    cursor:pointer;

    color:white;

    font-weight:600;

    margin-right:10px;
}

.edit-btn{
    background:#0d6efd;
}

.delete-btn{
    background:#dc3545;
}

.publish-btn{

    background:#198754;

    color:white;

    text-decoration:none;

    padding:12px 20px;

    border-radius:8px;

    display:inline-block;

    margin-bottom:25px;

    font-weight:bold;
}

</style>

<link rel="stylesheet" href="../Content/LecturerPortal.css" />

</head>

<body>

<form id="form1" runat="server">

<div class="container">

<h1 class="page-title">
📢 Announcement History
</h1>

<a href="PublishAnnouncement.aspx"
class="publish-btn">

* Publish New Announcement

  </a>

<asp:Repeater
ID="rptAnnouncement"
runat="server"
OnItemCommand="rptAnnouncement_ItemCommand">

<ItemTemplate>

<div class="post-card">

<div class="post-title">
    <%# Eval("Title") %>
</div>

<div class="post-course">
    Course :
    <%# Eval("CourseName") %>
</div>

<div class="post-date">
    Target :
    <%# Eval("TargetRole") %>
</div>

<div class="post-date">
    Posted :
    <%# Eval("CreatedDate","{0:dd MMM yyyy hh:mm tt}") %>
</div>

<div class="post-message">
    <%# Eval("Message") %>
</div>

<asp:Button
    ID="btnEdit"
    runat="server"
    Text="Edit"
    CssClass="action-btn edit-btn"
    CommandName="EditAnnouncement"
    CommandArgument='<%# Eval("AnnouncementID") %>'
    Visible='<%# Convert.ToBoolean(Eval("CanManage")) %>' />

<asp:Button
    ID="btnDelete"
    runat="server"
    Text="Delete"
    CssClass="action-btn delete-btn"
    CommandName="DeleteAnnouncement"
    CommandArgument='<%# Eval("AnnouncementID") %>'
    Visible='<%# Convert.ToBoolean(Eval("CanManage")) %>'
    OnClientClick="return confirm('Delete this announcement?');" />

</div>

</ItemTemplate>

</asp:Repeater>

</div>

</form>

</body>

</html>
