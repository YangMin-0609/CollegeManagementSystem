using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class Announcement : System.Web.UI.Page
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
                LoadAnnouncements();
            }
        }

        private void LoadAnnouncements()
        {
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

        SELECT
            a.AnnouncementID,
            a.Title,
            COALESCE(NULLIF(a.Content, ''), a.Message) AS Message,
            s.Subject_Name AS CourseName,
            a.CreatedDate AS CreatedDate,
            a.TargetRole,
            CASE
                WHEN a.UserID = @UserID THEN 1
                ELSE 0
            END AS CanManage

        FROM Announcement a

        LEFT JOIN Subject s
        ON a.SubjectID = s.SubjectID

        WHERE
        (
            a.UserID = @UserID
            OR a.TargetRole = 'Lecturer'
            OR a.TargetRole = 'All'
        )

        ORDER BY a.CreatedDate DESC";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@UserID",
                Session["UserID"]);

            SqlDataAdapter da =
                new SqlDataAdapter(cmd);

            DataTable dt =
                new DataTable();

            da.Fill(dt);

            rptAnnouncement.DataSource = dt;
            rptAnnouncement.DataBind();
        }

        protected void Page_Init(
            object sender,
            EventArgs e)
        {
            rptAnnouncement.ItemCommand +=
                rptAnnouncement_ItemCommand;
        }

        protected void rptAnnouncement_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int announcementID =
                Convert.ToInt32(
                e.CommandArgument);

            if (e.CommandName ==
                "DeleteAnnouncement")
            {
                DeleteAnnouncement(
                    announcementID);
            }

            if (e.CommandName ==
                "EditAnnouncement")
            {
                Response.Redirect(
                    "EditAnnouncement.aspx?ID="
                    + announcementID);
            }
        }

        private void DeleteAnnouncement(
            int announcementID)
        { 
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

        DELETE FROM Announcement

        WHERE AnnouncementID=@ID

        AND UserID=@UserID";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@ID",
                announcementID);

            cmd.Parameters.AddWithValue(
                "@UserID",
                Session["UserID"]);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadAnnouncements();
        }
    }

}
