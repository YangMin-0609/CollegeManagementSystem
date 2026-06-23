using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    public partial class AssignedCourses : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager
            .ConnectionStrings["AssignmentDB"]
            .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LecturerID"] == null)
            {
                Response.Redirect("LecturerLogin.aspx");
            }

            if (!IsPostBack)
            {
                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

            SELECT
                s.SubjectID AS CourseID,
                ISNULL(s.Subject_Code, 'SUB' + CAST(s.SubjectID AS VARCHAR(10))) AS CourseCode,
                s.Subject_Name AS CourseName,
                'Semester ' + CAST(s.Semester AS VARCHAR(10)) AS Semester
            FROM Subject s
            WHERE s.Lecturer_Id = @LecturerID
            ORDER BY s.Subject_Name";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@LecturerID",
                Session["LecturerID"]);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            gvCourses.DataSource = dt;
            gvCourses.DataBind();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("LecturerDashboard.aspx");
        }
    }
}
