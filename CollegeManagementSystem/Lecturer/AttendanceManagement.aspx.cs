using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class AttendanceManagement : System.Web.UI.Page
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
                txtDate.Text =
                    DateTime.Now.ToString("yyyy-MM-dd");

                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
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

                conn.Open();

                ddlCourse.DataSource =
                    cmd.ExecuteReader();

                ddlCourse.DataTextField =
                    "CourseName";

                ddlCourse.DataValueField =
                    "CourseID";

                ddlCourse.DataBind();
            }

            if (ddlCourse.Items.Count > 0)
            {
                LoadStudents();
            }
        }

        protected void ddlCourse_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadStudents();
        }

        protected void txtDate_TextChanged(
            object sender,
            EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            if (ddlCourse.Items.Count == 0)
            {
                return;
            }

            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                string query = @"

                SELECT

                    st.StudentID,
                    st.Student_Name AS StudentName,
                    CASE
                        WHEN a.AttendenceID IS NULL THEN 'Present'
                        WHEN a.Attendence = 1 THEN 'Present'
                        ELSE 'Absent'
                    END AS Status
                FROM StudentEnrollment e
                INNER JOIN Student st ON e.StudentID = st.StudentID
                LEFT JOIN ATTENDENCE a
                    ON a.StudentID = st.StudentID
                   AND a.SubjectID = e.SubjectID
                   AND a.AttendenceDate = @AttendanceDate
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

                cmd.Parameters.AddWithValue(
                    "@AttendanceDate",
                    Convert.ToDateTime(
                    txtDate.Text));

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                gvStudents.DataSource = dt;
                gvStudents.DataBind();
            }
        }

        protected void gvStudents_RowDataBound(
            object sender,
            GridViewRowEventArgs e)
        {
            if (e.Row.RowType ==
                DataControlRowType.DataRow)
            {
                DropDownList ddl =
                    (DropDownList)e.Row.FindControl(
                    "ddlStatus");

                string status =
                    DataBinder.Eval(
                    e.Row.DataItem,
                    "Status").ToString();

                ddl.SelectedValue = status;
            }
        }

        protected void btnSave_Click(
            object sender,
            EventArgs e)
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                conn.Open();

                foreach (GridViewRow row
                    in gvStudents.Rows)
                {
                    int studentID =
                        Convert.ToInt32(
                        row.Cells[0].Text);

                    DropDownList ddl =
                        (DropDownList)
                        row.FindControl(
                        "ddlStatus");

                    bool isPresent =
                        ddl.SelectedValue == "Present";

                    string query = @"

IF EXISTS
(
    SELECT *
    FROM ATTENDENCE

    WHERE StudentID=@StudentID
    AND SubjectID=@SubjectID
    AND AttendenceDate=@AttendenceDate
)

BEGIN

    UPDATE ATTENDENCE

    SET Attendence=@Attendence,
        UserID=@UserID

    WHERE StudentID=@StudentID
    AND SubjectID=@SubjectID
    AND AttendenceDate=@AttendenceDate

END

ELSE

BEGIN

    INSERT INTO ATTENDENCE
    (
        StudentID,
        UserID,
        SubjectID,
        AttendenceDate,
        Attendence
    )

    VALUES
    (
        @StudentID,
        @UserID,
        @SubjectID,
        @AttendenceDate,
        @Attendence
    )

END";

                    SqlCommand cmd =
                        new SqlCommand(
                        query,
                        conn);

                    cmd.Parameters.AddWithValue(
                        "@StudentID",
                        studentID);

                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        ddlCourse.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@AttendenceDate",
                        Convert.ToDateTime(
                        txtDate.Text));

                    cmd.Parameters.AddWithValue(
                        "@Attendence",
                        isPresent);

                    cmd.Parameters.AddWithValue(
                        "@UserID",
                        Session["UserID"]);

                    cmd.ExecuteNonQuery();
                }
            }

            lblMessage.Text =
                "Attendance Saved Successfully.";

            LoadStudents();
        }
    }
}
