using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class CalendarEdit : System.Web.UI.Page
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

        private int? CalendarID => string.IsNullOrEmpty(Request.QueryString["CalendarID"]) ? (int?)null : Convert.ToInt32(Request.QueryString["CalendarID"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (CalendarID.HasValue)
                {
                    litTitle.Text = "Edit Event";
                    LoadEvent();
                }
            }
        }

        private void LoadEvent()
        {
            try
            {
                var dt = DB.Query("SELECT * FROM dbo.AcademicCalendar WHERE CalendarID = @ID", new[] { new SqlParameter("@ID", CalendarID.Value) });
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtName.Text = row["EventName"].ToString();
                    txtDate.Text = Convert.ToDateTime(row["EventDate"]).ToString("yyyy-MM-dd");
                    txtDescription.Text = row["Description"].ToString();
                    txtType.Text = row["EventType"].ToString();
                    chkActive.Checked = Convert.ToBoolean(row["IsActive"]);
                }
            }
            catch (SqlException ex)
            {
                // If the AcademicCalendar table does not exist or there is a DB error, show a friendly message
                lblMessage.Text = "Database error: " + ex.Message;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtDate.Text))
            {
                lblMessage.Text = "Event Name and Date are required.";
                return;
            }

            string name = txtName.Text;
            DateTime date = DateTime.Parse(txtDate.Text);
            string desc = txtDescription.Text;
            string type = txtType.Text;
            bool active = chkActive.Checked;

            string sql;
            SqlParameter[] parameters;
            if (CalendarID.HasValue)
            {
                sql = @"UPDATE AcademicCalendar SET EventName=@Name, EventDate=@Date, Description=@Desc, EventType=@Type, IsActive=@Active WHERE CalendarID=@ID";
                parameters = new[]
                {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Date", date),
                    new SqlParameter("@Desc", desc),
                    new SqlParameter("@Type", type),
                    new SqlParameter("@Active", active),
                    new SqlParameter("@ID", CalendarID.Value)
                };
            }
            else
            {
                sql = @"INSERT INTO AcademicCalendar (EventName, EventDate, Description, EventType, IsActive)
                        VALUES (@Name, @Date, @Desc, @Type, @Active)";
                parameters = new[]
                {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Date", date),
                    new SqlParameter("@Desc", desc),
                    new SqlParameter("@Type", type),
                    new SqlParameter("@Active", active)
                };
            }

            try
            {
                int rows = DB.NonQuery(sql.Replace("AcademicCalendar", "dbo.AcademicCalendar"), parameters);
                if (rows > 0)
                    Response.Redirect("Calendar.aspx");
                else
                    lblMessage.Text = "Save failed.";
            }
            catch (SqlException ex)
            {
                // Surface DB errors in the UI so the admin can fix DB/schema
                lblMessage.Text = "Database error: " + ex.Message;
            }
        }
    }
}