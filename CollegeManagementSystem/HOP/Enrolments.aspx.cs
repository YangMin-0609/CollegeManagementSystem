using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class Enrolments : System.Web.UI.Page
    {
        // ---------- Local DB helper ----------
        private static class DB
        {
            private static string connStr = ConfigurationManager.ConnectionStrings["CollegeDB"].ConnectionString;

            public static DataTable Query(string sql, SqlParameter[] p = null)
            {
                using (var c = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, c))
                {
                    if (p != null) cmd.Parameters.AddRange(p);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }

            public static int NonQuery(string sql, SqlParameter[] p = null)
            {
                using (var c = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, c))
                {
                    if (p != null) cmd.Parameters.AddRange(p);
                    c.Open();
                    return cmd.ExecuteNonQuery();
                }
            }

            public static object Scalar(string sql, SqlParameter[] p = null)
            {
                using (var c = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, c))
                {
                    if (p != null) cmd.Parameters.AddRange(p);
                    c.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        // ---------- Role check ----------
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "HOP")
                Response.Redirect("~/Account/Login.aspx?access=denied");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEnrolments();
                LoadDropdowns();
            }
        }

        private void LoadDropdowns()
        {
            // ---- Load Students ----
            DataTable dtStudents = DB.Query("SELECT StudentID, Student_Name FROM Student WHERE Student_EnrolmentStatus = 1 ORDER BY Student_Name");
            ddlStudent.DataSource = dtStudents;
            ddlStudent.DataTextField = "Student_Name";   // <-- THIS was missing
            ddlStudent.DataValueField = "StudentID";     // <-- THIS was missing
            ddlStudent.DataBind();
            ddlStudent.Items.Insert(0, new ListItem("-- Select Student --", ""));

            // ---- Load Subjects ----
            DataTable dtSubjects = DB.Query("SELECT SubjectID, Subject_Name FROM Subject ORDER BY Subject_Name");
            ddlSubject.DataSource = dtSubjects;
            ddlSubject.DataTextField = "Subject_Name";   // <-- THIS was missing
            ddlSubject.DataValueField = "SubjectID";     // <-- THIS was missing
            ddlSubject.DataBind();
            ddlSubject.Items.Insert(0, new ListItem("-- Select Subject --", ""));
        }

        private void LoadEnrolments()
        {
            try
            {
                string sql = @"SELECT e.EnrollmentID, s.Student_Name, sub.Subject_Name, e.Status, e.EnrollmentDate, e.DroppedDate
                           FROM StudentEnrollment e
                           JOIN Student s ON e.StudentID = s.StudentID
                           JOIN Subject sub ON e.SubjectID = sub.SubjectID
                           ORDER BY e.EnrollmentDate DESC";
                gvEnrolments.DataSource = DB.Query(sql);
                gvEnrolments.DataBind();
            }
            catch
            {
                // If StudentEnrollment table doesn't exist, show empty grid.
                gvEnrolments.DataSource = null;
                gvEnrolments.DataBind();
            }
        }

        protected void btnEnrol_Click(object sender, EventArgs e)
        {
            // ---- Validate selection ----
            if (string.IsNullOrEmpty(ddlStudent.SelectedValue) || ddlStudent.SelectedValue == "")
            {
                // Optionally show a message
                return;
            }
            if (string.IsNullOrEmpty(ddlSubject.SelectedValue) || ddlSubject.SelectedValue == "")
            {
                return;
            }

            int studentId = int.Parse(ddlStudent.SelectedValue);
            int subjectId = int.Parse(ddlSubject.SelectedValue);

            // ---- Check if already enrolled ----
            object existing = 0;
            try
            {
                existing = DB.Scalar(
                    "SELECT COUNT(*) FROM StudentEnrollment WHERE StudentID = @SID AND SubjectID = @SubID AND Status = 'Enrolled'",
                    new[] { new SqlParameter("@SID", studentId), new SqlParameter("@SubID", subjectId) });
            }
            catch
            {
                // Table missing or other DB error - do not proceed with enrollment
                return;
            }
            if (Convert.ToInt32(existing) > 0)
            {
                // You can display a message – add a Label if needed.
                return;
            }

            // ---- Enrol ----
            try
            {
                DB.NonQuery(
                    "INSERT INTO StudentEnrollment (StudentID, SubjectID, EnrollmentDate, Status) VALUES (@SID, @SubID, GETDATE(), 'Enrolled')",
                    new[] { new SqlParameter("@SID", studentId), new SqlParameter("@SubID", subjectId) });
            }
            catch
            {
                // ignore errors if table missing
                return;
            }

            LoadEnrolments();
        }

        protected void gvEnrolments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int enrolId = Convert.ToInt32(gvEnrolments.DataKeys[e.RowIndex].Value);
                DB.NonQuery("UPDATE StudentEnrollment SET Status='Dropped', DroppedDate=GETDATE() WHERE EnrollmentID=@ID",
                            new[] { new SqlParameter("@ID", enrolId) });
            }
            catch
            {
                // ignore if table missing
            }
            LoadEnrolments();
        }
    }
}