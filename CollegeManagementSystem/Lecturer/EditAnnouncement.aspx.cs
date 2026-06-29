using System;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    public partial class EditAnnouncement
    : System.Web.UI.Page
    {
        string connStr =
        ConfigurationManager
        .ConnectionStrings["AssignmentDB"]
        .ConnectionString;

    int announcementID;

        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (Session["LecturerID"] == null)
            {
                Response.Redirect(
                    "LecturerLogin.aspx");
            }

            if (!int.TryParse(Request.QueryString["ID"], out announcementID))
            {
                Response.Redirect("Announcement.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadAnnouncement();
            }
        }

        private void LoadAnnouncement()
        {
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

        SELECT
            Title,
            COALESCE(NULLIF(Content, ''), Message) AS Message

        FROM Announcement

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

            SqlDataReader reader =
                cmd.ExecuteReader();

            if (reader.Read())
            {
                txtTitle.Text =
                    reader["Title"].ToString();

                txtMessage.Text =
                    reader["Message"].ToString();
            }

            conn.Close();
        }

        protected void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"

        UPDATE Announcement

        SET
            Title=@Title,
            Message=@Message,
            Content=@Message

        WHERE AnnouncementID=@ID

        AND UserID=@UserID";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@Title",
                txtTitle.Text);

            cmd.Parameters.AddWithValue(
                "@Message",
                txtMessage.Text);

            cmd.Parameters.AddWithValue(
                "@ID",
                announcementID);

            cmd.Parameters.AddWithValue(
                "@UserID",
                Session["UserID"]);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();

            Response.Redirect(
                "Announcement.aspx");
        }
    }


}
     
