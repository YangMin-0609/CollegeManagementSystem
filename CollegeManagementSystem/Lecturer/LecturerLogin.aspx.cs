using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace StudentManagementSystem
{
    public partial class LecturerLogin : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string connStr =
            ConfigurationManager
            .ConnectionStrings["AssignmentDB"]
            .ConnectionString;

            SqlConnection conn =
                new SqlConnection(connStr);

            string query = @"
        SELECT l.LecturerID, l.UserID, l.Lecturer_Name
        FROM Lecturer l
        INNER JOIN Users u ON l.UserID = u.UserID
        WHERE u.Email = @Email
          AND u.PasswordHash = @PasswordHash
          AND u.User_Role = 'Lecturer'
          AND u.IsActive = 1";

            SqlCommand cmd =
                new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue(
                "@Email",
                txtEmail.Text);

            cmd.Parameters.AddWithValue(
                "@PasswordHash",
                HashPassword(txtPassword.Text));

            conn.Open();

            SqlDataReader reader =
                cmd.ExecuteReader();

            if (reader.Read())
            {
                Session["LecturerID"] =
                    reader["LecturerID"].ToString();

                Session["UserID"] =
                    reader["UserID"].ToString();

                Session["FullName"] =
                    reader["Lecturer_Name"].ToString();

                Session["UserRole"] = "Lecturer";
                FormsAuthentication.SetAuthCookie(txtEmail.Text.Trim(), false);

                Response.Redirect(
                    "LecturerDashboard.aspx");
            }
            else
            {
                lblMessage.Text =
                    "Invalid Email or Password";
            }

            conn.Close();
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }

    }

}
