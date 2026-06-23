using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class Subjects : System.Web.UI.Page
    {
        // ---- Local DB helper ----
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

        // ---- Role check ----
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated) { Response.Redirect("~/Account/Login.aspx"); return; }
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "HOP")
                Response.Redirect("~/Account/Login.aspx?access=denied");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadSubjects();
        }

        private void LoadSubjects()
        {
            // Try multiple variants to tolerate different column names (LecturerID vs Lecturer_Id)
            string[] queries = new[]
            {
                @"SELECT s.*, c.Course_Name, l.Lecturer_Name
                           FROM Subject s
                           LEFT JOIN Course c ON s.CourseID = c.CourseID
                           LEFT JOIN Lecturer l ON s.LecturerID = l.LecturerID
                           ORDER BY s.Subject_Name",
                @"SELECT s.*, c.Course_Name, l.Lecturer_Name
                           FROM Subject s
                           LEFT JOIN Course c ON s.CourseID = c.CourseID
                           LEFT JOIN Lecturer l ON s.Lecturer_Id = l.LecturerID
                           ORDER BY s.Subject_Name",
                @"SELECT s.*, c.Course_Name
                           FROM Subject s
                           LEFT JOIN Course c ON s.CourseID = c.CourseID
                           ORDER BY s.Subject_Name"
            };

            DataTable dt = null;
            foreach (var q in queries)
            {
                try
                {
                    dt = DB.Query(q);
                    if (dt != null) break;
                }
                catch
                {
                    // try next variant
                }
            }

            gvSubjects.DataSource = dt;
            gvSubjects.DataBind();
        }

        protected void gvSubjects_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvSubjects.DataKeys[e.NewEditIndex].Value);
            Response.Redirect($"SubjectEdit.aspx?SubjectID={id}");
        }

        protected void gvSubjects_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvSubjects.DataKeys[e.RowIndex].Value);
            DB.NonQuery("DELETE FROM Subject WHERE SubjectID = @ID", new[] { new SqlParameter("@ID", id) });
            LoadSubjects();
        }
    }
}