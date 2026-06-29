using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    public partial class PublishAnnouncement
    : System.Web.UI.Page
    {
        string connStr =
        ConfigurationManager
        .ConnectionStrings["AssignmentDB"]
        .ConnectionString;

    protected void Page_Load(
        object sender,
        EventArgs e)
        {
            if (Session["LecturerID"] == null)
            {
                Response.Redirect(
                    "LecturerLogin.aspx");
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

        protected void btnPublish_Click(
            object sender,
            EventArgs e)
        {
            if
            (
                txtTitle.Text.Trim() == "" ||
                txtMessage.Text.Trim() == ""
            )
            {
                lblMsg.Text =
                    "Please complete all fields.";
                return;
            }

            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

        INSERT INTO Announcement
        (
            UserID,
            SubjectID,
            Title,
            Message,
            Content,
            TargetRole,
            CreatedDate
        )

        VALUES
        (
            @UserID,
            @SubjectID,
            @Title,
            @Message,
            @Message,
            'Student',
            GETDATE()
        )";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@UserID",
                Session["UserID"]);

            cmd.Parameters.AddWithValue(
                "@SubjectID",
                ddlCourse.SelectedValue);

            cmd.Parameters.AddWithValue(
                "@Title",
                txtTitle.Text);

            cmd.Parameters.AddWithValue(
                "@Message",
                txtMessage.Text);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();

            Response.Redirect(
                "Announcement.aspx");
        }
    }


}
