using System;

using System.Web.Security;

namespace StudentManagementSystem
{
    public partial class LecturerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LecturerID"] == null)
            {
                Response.Redirect(
                    "LecturerLogin.aspx");
            }

            if (!IsPostBack)
            {
                lblName.Text =
                    Session["FullName"].ToString();
            }
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageProfile.aspx");
        }

        protected void btnCourses_Click(object sender, EventArgs e)
        {
            Response.Redirect("AssignedCourses.aspx");
        }

        protected void btnAttendance_Click(object sender, EventArgs e)
        {
            Response.Redirect("AttendanceManagement.aspx");
        }

        protected void btnAssessment_Click(
        object sender,
        EventArgs e)
        {
            Response.Redirect(
                "AssessmentManagement.aspx");
        }

        protected void btnProgress_Click(object sender, EventArgs e)
        {
            Response.Redirect("AcademicProgress.aspx");
        }

        protected void btnAnnouncement_Click(object sender, EventArgs e)
        {
            Response.Redirect("Announcement.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();

            Response.Redirect(
                "../Account/Login.aspx");
        }
    }
}
