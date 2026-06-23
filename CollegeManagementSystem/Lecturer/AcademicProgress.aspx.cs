using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class AcademicProgress : System.Web.UI.Page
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

                if (ddlCourse.Items.Count > 0)
                {
                    LoadProgress();
                }
            }
        }

        private void LoadCourses()
        {
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

            SELECT
                s.SubjectID AS CourseID,
                s.Subject_Name AS CourseName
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

            ddlCourse.DataSource = dt;
            ddlCourse.DataTextField = "CourseName";
            ddlCourse.DataValueField = "CourseID";
            ddlCourse.DataBind();
        }

        protected void ddlCourse_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadProgress();
        }

        private void LoadProgress()
        {
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

            SELECT

                st.StudentID,
                st.Student_Name AS StudentName,

                (
                    SELECT
                    CAST(
                    SUM(
                    CASE WHEN a.Attendence = 1 THEN 1 ELSE 0 END
                    ) * 100.0
                    /
                    NULLIF(COUNT(*),0)
                    AS DECIMAL(5,2)
                    )

                    FROM ATTENDENCE a

                    WHERE a.StudentID = st.StudentID
                    AND a.SubjectID = @SubjectID

                ) AS AttendanceRate,

                ISNULL
                (
                    ass.Marks,
                    0
                ) AS TotalMark,

                ISNULL
                (
                    ass.Grade,
                    'N/A'
                ) AS Grade

            FROM StudentEnrollment e
            INNER JOIN Student st ON e.StudentID = st.StudentID

            LEFT JOIN SubjectMarks ass
            ON ass.StudentID = st.StudentID
            AND ass.SubjectID = e.SubjectID

            WHERE e.SubjectID = @SubjectID
              AND e.Status = 'Enrolled'
              AND EXISTS
              (
                  SELECT 1 FROM Subject sub
                  WHERE sub.SubjectID = e.SubjectID
                    AND sub.Lecturer_Id = @LecturerID
              )
            ORDER BY st.Student_Name";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@SubjectID",
                ddlCourse.SelectedValue);

            cmd.Parameters.AddWithValue(
                "@LecturerID",
                Session["LecturerID"]);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            dt.Columns.Add("Status");

            int totalStudents = dt.Rows.Count;
            int lowAttendance = 0;
            int lowMarks = 0;
            int atRisk = 0;

            foreach (DataRow row in dt.Rows)
            {
                double attendance =
                    row["AttendanceRate"] == DBNull.Value
                    ? 0
                    : Convert.ToDouble(
                    row["AttendanceRate"]);

                double mark =
                    Convert.ToDouble(
                    row["TotalMark"]);

                string status;

                bool hasLowAttendance = attendance < 75;
                bool hasLowMarks = mark < 50;

                if (hasLowAttendance)
                    lowAttendance++;

                if (hasLowMarks)
                    lowMarks++;

                if (hasLowAttendance || hasLowMarks)
                {
                    status = "At Risk";
                    atRisk++;
                }
                else
                {
                    status = "Good";
                }

                row["Status"] = status;
            }

            gvProgress.DataSource = dt;
            gvProgress.DataBind();

            lblTotalStudents.Text =
                totalStudents.ToString();

            lblLowAttendance.Text =
                lowAttendance.ToString();

            lblLowMarks.Text =
                lowMarks.ToString();

            lblAtRisk.Text =
                atRisk.ToString();
        }

        protected void gvProgress_RowDataBound(
            object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType ==
                DataControlRowType.DataRow)
            {
                string status =
                    e.Row.Cells[5].Text;

                if (status == "At Risk")
                {
                    e.Row.Cells[5].ForeColor =
                        System.Drawing.Color.Red;
                }
                else if (status == "Good")
                {
                    e.Row.Cells[5].ForeColor =
                        System.Drawing.Color.Green;
                }
                else
                {
                    e.Row.Cells[5].ForeColor =
                        System.Drawing.Color.Orange;
                }
            }
        }
    }
}
