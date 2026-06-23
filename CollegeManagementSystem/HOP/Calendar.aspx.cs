using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class Calendar : System.Web.UI.Page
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
            if (!IsPostBack) LoadCalendar();
        }

        private void LoadCalendar()
        {
            try
            {
                gvCalendar.DataSource = DB.Query("SELECT * FROM AcademicCalendar ORDER BY EventDate");
                gvCalendar.DataBind();
            }
            catch
            {
                // If the AcademicCalendar table doesn't exist, show an empty grid instead of throwing
                gvCalendar.DataSource = null;
                gvCalendar.DataBind();
            }
        }

        protected void gvCalendar_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int id = Convert.ToInt32(gvCalendar.DataKeys[e.NewEditIndex].Value);
            Response.Redirect($"CalendarEdit.aspx?CalendarID={id}");
        }

        protected void gvCalendar_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvCalendar.DataKeys[e.RowIndex].Value);
                DB.NonQuery("DELETE FROM AcademicCalendar WHERE CalendarID = @ID", new[] { new SqlParameter("@ID", id) });
            }
            catch
            {
                // ignore if table missing
            }
            LoadCalendar();
        }
    }
}