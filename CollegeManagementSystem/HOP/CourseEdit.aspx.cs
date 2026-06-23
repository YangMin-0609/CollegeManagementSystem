using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace CollegeManagementSystem.HOP
{
    public partial class CourseEdit : System.Web.UI.Page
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

        private int? CourseID => string.IsNullOrEmpty(Request.QueryString["CourseID"]) ? (int?)null : Convert.ToInt32(Request.QueryString["CourseID"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (CourseID.HasValue)
                {
                    litTitle.Text = "Edit Course";
                    LoadCourse();
                }
            }
        }

        private void LoadCourse()
        {
            var dt = DB.Query("SELECT * FROM Course WHERE CourseID = @ID", new[] { new SqlParameter("@ID", CourseID.Value) });
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                // Safely read columns only when present in the returned schema
                if (dt.Columns.Contains("Course_Name")) txtName.Text = row["Course_Name"].ToString();
                else if (dt.Columns.Contains("Name")) txtName.Text = row["Name"].ToString();

                if (dt.Columns.Contains("Course_Code")) txtCode.Text = row["Course_Code"].ToString();
                else if (dt.Columns.Contains("Code")) txtCode.Text = row["Code"].ToString();

                if (dt.Columns.Contains("Credits")) txtCredits.Text = row["Credits"].ToString();
                else if (dt.Columns.Contains("Credit")) txtCredits.Text = row["Credit"].ToString();

                if (dt.Columns.Contains("Course_Description")) txtDescription.Text = row["Course_Description"].ToString();
                else if (dt.Columns.Contains("Description")) txtDescription.Text = row["Description"].ToString();

                if (dt.Columns.Contains("IsActive")) chkActive.Checked = Convert.ToBoolean(row["IsActive"]);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                lblMessage.Text = "Course name is required.";
                return;
            }

            string name = txtName.Text;
            string code = txtCode.Text;
            int credits = int.TryParse(txtCredits.Text, out int c) ? c : 3;
            string desc = txtDescription.Text;
            bool active = chkActive.Checked;

            // Determine which columns exist in the Course table and build SQL dynamically
            bool hasCourseName = ColumnExists("Course", "Course_Name") || ColumnExists("Course", "Name");
            bool hasCode = ColumnExists("Course", "Course_Code") || ColumnExists("Course", "Code");
            bool hasCredits = ColumnExists("Course", "Credits") || ColumnExists("Course", "Credit");
            bool hasDesc = ColumnExists("Course", "Course_Description") || ColumnExists("Course", "Description");
            bool hasIsActive = ColumnExists("Course", "IsActive");
            bool hasCourseDate = ColumnExists("Course", "Course_Date") || ColumnExists("Course", "CreatedAt");

            string sql;
            var paramList = new List<SqlParameter>();

            if (CourseID.HasValue)
            {
                var sets = new List<string>();
                if (hasCourseName) { sets.Add("Course_Name=@Name"); paramList.Add(new SqlParameter("@Name", name)); }
                if (hasCode) { sets.Add("Course_Code=@Code"); paramList.Add(new SqlParameter("@Code", code)); }
                if (hasCredits) { sets.Add("Credits=@Credits"); paramList.Add(new SqlParameter("@Credits", credits)); }
                if (hasDesc) { sets.Add("Course_Description=@Desc"); paramList.Add(new SqlParameter("@Desc", desc)); }
                if (hasIsActive) { sets.Add("IsActive=@Active"); paramList.Add(new SqlParameter("@Active", active)); }

                if (sets.Count == 0)
                {
                    lblMessage.Text = "No writable columns found for Course update.";
                    return;
                }

                sql = $"UPDATE Course SET {string.Join(", ", sets)} WHERE CourseID=@ID";
                paramList.Add(new SqlParameter("@ID", CourseID.Value));
            }
            else
            {
                var cols = new List<string>();
                var vals = new List<string>();
                if (hasCourseName) { cols.Add("Course_Name"); vals.Add("@Name"); paramList.Add(new SqlParameter("@Name", name)); }
                if (hasCode) { cols.Add("Course_Code"); vals.Add("@Code"); paramList.Add(new SqlParameter("@Code", code)); }
                if (hasCredits) { cols.Add("Credits"); vals.Add("@Credits"); paramList.Add(new SqlParameter("@Credits", credits)); }
                if (hasDesc) { cols.Add("Course_Description"); vals.Add("@Desc"); paramList.Add(new SqlParameter("@Desc", desc)); }
                if (hasIsActive) { cols.Add("IsActive"); vals.Add("@Active"); paramList.Add(new SqlParameter("@Active", active)); }
                if (hasCourseDate) { cols.Add("Course_Date"); vals.Add("GETDATE()"); }

                if (cols.Count == 0)
                {
                    lblMessage.Text = "No writable columns found for Course insert.";
                    return;
                }

                // Build VALUES clause: exclude GETDATE entries from parameter list
                string valuesClause = string.Join(", ", vals);
                sql = $"INSERT INTO Course ({string.Join(", ", cols)}) VALUES ({valuesClause})";
            }

            int rows = DB.NonQuery(sql, paramList.ToArray());
            if (rows > 0)
                Response.Redirect("Courses.aspx");
            else
                lblMessage.Text = "Save failed.";
        }

        private bool ColumnExists(string table, string column)
        {
            try
            {
                var res = DB.Scalar("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @t AND COLUMN_NAME = @c",
                    new[] { new SqlParameter("@t", table), new SqlParameter("@c", column) });
                return Convert.ToInt32(res) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}