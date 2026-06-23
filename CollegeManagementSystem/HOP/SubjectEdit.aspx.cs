using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class SubjectEdit : System.Web.UI.Page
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

        private int? SubjectID => string.IsNullOrEmpty(Request.QueryString["SubjectID"]) ? (int?)null : Convert.ToInt32(Request.QueryString["SubjectID"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                if (SubjectID.HasValue)
                {
                    litTitle.Text = "Edit Subject";
                    LoadSubject();
                }
            }
        }

        private void LoadDropdowns()
        {
            // ---- Load Courses ----
            DataTable dtCourses = DB.Query("SELECT CourseID, Course_Name FROM Course WHERE IsActive = 1 ORDER BY Course_Name");
            ddlCourse.DataSource = dtCourses;
            ddlCourse.DataTextField = "Course_Name";
            ddlCourse.DataValueField = "CourseID";
            ddlCourse.DataBind();
            // Add a default "Select" item at index 0
            ddlCourse.Items.Insert(0, new ListItem("-- Select Course --", ""));

            // ---- Load Lecturers ----
            DataTable dtLect = DB.Query("SELECT LecturerID, Lecturer_Name FROM Lecturer ORDER BY Lecturer_Name");
            ddlLecturer.DataSource = dtLect;
            ddlLecturer.DataTextField = "Lecturer_Name";
            ddlLecturer.DataValueField = "LecturerID";
            ddlLecturer.DataBind();
            ddlLecturer.Items.Insert(0, new ListItem("-- Select Lecturer --", ""));
        }

        private void LoadSubject()
        {
            var dt = DB.Query("SELECT * FROM Subject WHERE SubjectID = @ID", new[] { new SqlParameter("@ID", SubjectID.Value) });
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtName.Text = row["Subject_Name"].ToString();
                txtCode.Text = row["Subject_Code"].ToString();
                txtCredits.Text = row["Credits"].ToString();
                txtSemester.Text = row["Semester"].ToString();
                txtYear.Text = row["Year"].ToString();
                // Set the selected value in the dropdowns
                if (!string.IsNullOrEmpty(row["CourseID"].ToString()))
                    ddlCourse.SelectedValue = row["CourseID"].ToString();
                if (row["Lecturer_Id"] != DBNull.Value && !string.IsNullOrEmpty(row["Lecturer_Id"].ToString()))
                    ddlLecturer.SelectedValue = row["Lecturer_Id"].ToString();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // ---- Validate ----
            if (string.IsNullOrEmpty(txtName.Text))
            {
                lblMessage.Text = "Subject Name is required.";
                return;
            }
            if (string.IsNullOrEmpty(ddlCourse.SelectedValue))
            {
                lblMessage.Text = "Please select a Course.";
                return;
            }

            string name = txtName.Text;
            string code = txtCode.Text;
            int credits = int.TryParse(txtCredits.Text, out int c) ? c : 3;
            int semester = int.TryParse(txtSemester.Text, out int sem) ? sem : 1;
            int year = int.TryParse(txtYear.Text, out int yr) ? yr : 2024;
            int courseId = int.Parse(ddlCourse.SelectedValue);
            int? lecturerId = string.IsNullOrEmpty(ddlLecturer.SelectedValue) ? (int?)null : int.Parse(ddlLecturer.SelectedValue);

            string sql;
            SqlParameter[] parameters;

            if (SubjectID.HasValue)
            {
                sql = @"UPDATE Subject SET Subject_Name=@Name, Subject_Code=@Code, Credits=@Credits, 
                        Semester=@Semester, Year=@Year, CourseID=@CourseID, Lecturer_Id=@LecturerId
                        WHERE SubjectID=@ID";
                parameters = new[]
                {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Code", code),
                    new SqlParameter("@Credits", credits),
                    new SqlParameter("@Semester", semester),
                    new SqlParameter("@Year", year),
                    new SqlParameter("@CourseID", courseId),
                    new SqlParameter("@LecturerId", (object)lecturerId ?? DBNull.Value),
                    new SqlParameter("@ID", SubjectID.Value)
                };
            }
            else
            {
                sql = @"INSERT INTO Subject (Subject_Name, Subject_Code, Credits, Semester, Year, CourseID, Lecturer_Id)
                        VALUES (@Name, @Code, @Credits, @Semester, @Year, @CourseID, @LecturerId)";
                parameters = new[]
                {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Code", code),
                    new SqlParameter("@Credits", credits),
                    new SqlParameter("@Semester", semester),
                    new SqlParameter("@Year", year),
                    new SqlParameter("@CourseID", courseId),
                    new SqlParameter("@LecturerId", (object)lecturerId ?? DBNull.Value)
                };
            }

            int rows = DB.NonQuery(sql, parameters);
            if (rows > 0)
                Response.Redirect("Subjects.aspx");
            else
                lblMessage.Text = "Save failed. Please try again.";
        }
    }
}