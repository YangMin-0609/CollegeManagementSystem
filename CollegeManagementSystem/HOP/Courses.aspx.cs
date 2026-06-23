using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class Courses : System.Web.UI.Page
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
            if (!IsPostBack) LoadCourses();
        }

        private void LoadCourses()
        {
            DataTable dt;
            try
            {
                dt = DB.Query("SELECT * FROM Course ORDER BY Course_Name");
            }
            catch
            {
                // try fallback column name
                try { dt = DB.Query("SELECT * FROM Course ORDER BY Name"); }
                catch { dt = null; }
            }

            if (dt == null)
            {
                gvCourses.DataSource = null;
                gvCourses.DataBind();
                return;
            }

            // Ensure the data source contains the fields the GridView expects.
            // If columns are named differently in the DB, create a projection table with expected names.
            bool hasCourseName = dt.Columns.Contains("Course_Name") || dt.Columns.Contains("Name");
            bool hasCode = dt.Columns.Contains("Course_Code") || dt.Columns.Contains("Code");
            bool hasCredits = dt.Columns.Contains("Credits") || dt.Columns.Contains("Credit");
            bool hasIsActive = dt.Columns.Contains("IsActive") || dt.Columns.Contains("Active");

            if (hasCourseName && hasCode && hasCredits && hasIsActive)
            {
                gvCourses.DataSource = dt;
                gvCourses.DataBind();
                return;
            }

            // Build projection
            var proj = new DataTable();
            proj.Columns.Add("Course_Name");
            proj.Columns.Add("Course_Code");
            proj.Columns.Add("Credits");
            proj.Columns.Add("IsActive");
            proj.Columns.Add("CourseID");

            foreach (DataRow r in dt.Rows)
            {
                var nr = proj.NewRow();
                nr["Course_Name"] = dt.Columns.Contains("Course_Name") ? r["Course_Name"] : (dt.Columns.Contains("Name") ? r["Name"] : "");
                nr["Course_Code"] = dt.Columns.Contains("Course_Code") ? r["Course_Code"] : (dt.Columns.Contains("Code") ? r["Code"] : "");
                nr["Credits"] = dt.Columns.Contains("Credits") ? r["Credits"] : (dt.Columns.Contains("Credit") ? r["Credit"] : DBNull.Value);
                nr["IsActive"] = dt.Columns.Contains("IsActive") ? r["IsActive"] : (dt.Columns.Contains("Active") ? r["Active"] : DBNull.Value);
                nr["CourseID"] = dt.Columns.Contains("CourseID") ? r["CourseID"] : (dt.Columns.Contains("ID") ? r["ID"] : DBNull.Value);
                proj.Rows.Add(nr);
            }

            gvCourses.DataSource = proj;
            gvCourses.DataBind();
        }

        protected void gvCourses_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvCourses.DataKeys[e.NewEditIndex].Value);
            Response.Redirect($"CourseEdit.aspx?CourseID={id}");
        }

        protected void gvCourses_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvCourses.DataKeys[e.RowIndex].Value);
            DB.NonQuery("DELETE FROM Course WHERE CourseID = @ID", new[] { new SqlParameter("@ID", id) });
            LoadCourses();
        }
    }
}