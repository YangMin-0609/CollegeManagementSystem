using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class Announcements : System.Web.UI.Page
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
            if (!IsPostBack) LoadAnnouncements();
        }

        private void LoadAnnouncements()
        {
            try
            {
                gvAnnouncements.DataSource = DB.Query("SELECT * FROM Announcement ORDER BY PostedDate DESC");
                gvAnnouncements.DataBind();
            }
            catch
            {
                // If Announcement table doesn't exist, show empty list instead of throwing
                gvAnnouncements.DataSource = null;
                gvAnnouncements.DataBind();
            }
        }

        protected void btnPost_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtContent.Text))
            {
                lblMessage.Text = "Title and Content are required.";
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            try
            {
                DB.NonQuery(
                    "INSERT INTO Announcement (UserID, Title, Content, TargetRole, PostedDate, IsActive) VALUES (@UserID, @Title, @Content, @TargetRole, GETDATE(), 1)",
                    new[]
                    {
                        new SqlParameter("@UserID", userId),
                        new SqlParameter("@Title", txtTitle.Text),
                        new SqlParameter("@Content", txtContent.Text),
                        new SqlParameter("@TargetRole", ddlTargetRole.SelectedValue)
                    });

                lblMessage.Text = "Announcement posted.";
                txtTitle.Text = txtContent.Text = "";
            }
            catch
            {
                // Likely the Announcement table is missing; show friendly message instead of crashing
                lblMessage.Text = "Unable to post announcement: announcements feature not available (missing table).";
                return;
            }

            LoadAnnouncements();
        }

        protected void gvAnnouncements_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvAnnouncements.DataKeys[e.RowIndex].Value);
                DB.NonQuery("DELETE FROM Announcement WHERE AnnouncementID = @ID", new[] { new SqlParameter("@ID", id) });
            }
            catch
            {
                // ignore if table missing
            }
            LoadAnnouncements();
        }
    }
}