using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    public partial class ViewStudents : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager
            .ConnectionStrings["AssignmentDB"]
            .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            //only lecturer able to use - validation
            string courseID =
            Request.QueryString["CourseID"];

            if (string.IsNullOrEmpty(courseID))
            {
                Response.Redirect("AssignedCourses.aspx");
            }
            if (Session["LecturerID"] == null)
            {
                Response.Redirect("LecturerLogin.aspx");
            }

            if (!IsPostBack)
            {
                LoadStudents();
            }
        }

        private void LoadStudents()
        {
            string courseID =
                Request.QueryString["CourseID"];

            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

            SELECT
                st.StudentID,
                st.Student_Name AS StudentName,
                st.Student_Email AS Email,
                c.Course_Name AS ProgrammeName
            FROM StudentEnrollment e
            INNER JOIN Student st ON e.StudentID = st.StudentID
            INNER JOIN Subject s ON e.SubjectID = s.SubjectID
            INNER JOIN Course c ON s.CourseID = c.CourseID
            WHERE e.SubjectID = @SubjectID
              AND e.Status = 'Enrolled'
              AND EXISTS
              (
                  SELECT 1
                  FROM Subject sub
                  WHERE sub.SubjectID = e.SubjectID
                    AND sub.Lecturer_Id = @LecturerID
              )
            ORDER BY st.Student_Name";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@SubjectID",
                courseID);

            cmd.Parameters.AddWithValue(
                "@LecturerID",
                Session["LecturerID"]);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            gvStudents.DataSource = dt;
            gvStudents.DataBind();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("AssignedCourses.aspx");
        }
    }
}
