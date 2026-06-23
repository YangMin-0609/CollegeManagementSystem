using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CollegeManagementSystem.HOP
{
    public partial class RegisterLecturer : System.Web.UI.Page
    {
        // ---------- Local DB helper (self-contained) ----------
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

        // ---------- Role check (only HOP can access) ----------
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

        // ---------- Password hashing ----------
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        // ---------- Register button click ----------
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                lblMessage.Text = "All fields are required.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string email = txtEmail.Text.Trim();

            // ----- Check if email already exists -----
            object existing = DB.Scalar("SELECT COUNT(*) FROM Users WHERE Email = @Email", new[] { new SqlParameter("@Email", email) });
            if (Convert.ToInt32(existing) > 0)
            {
                lblMessage.Text = "This email is already registered. Please use a different email.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // ----- Prepare data -----
            string name = txtName.Text;
            string password = txtPassword.Text;
            DateTime dob = DateTime.Parse(txtDOB.Text);
            string phone = txtPhone.Text;
            DateTime joinDate = DateTime.Parse(txtJoinDate.Text);

            string hashedPassword = HashPassword(password);

            // ----- Insert into Users table -----
            int userId = Convert.ToInt32(DB.Scalar(
                @"INSERT INTO Users (User_Role, Email, PasswordHash, IsActive, CreatedAt) 
                  VALUES ('Lecturer', @Email, @Hash, 1, GETDATE());
                  SELECT SCOPE_IDENTITY();",
                new[] { new SqlParameter("@Email", email), new SqlParameter("@Hash", hashedPassword) }));

            // ----- Insert into Lecturer table -----
            DB.NonQuery(
                @"INSERT INTO Lecturer (UserID, Lecturer_Name, Lecturer_DOB, Lecturer_Email, Lecturer_JoinDate, Lecturer_PhoneNumber)
                  VALUES (@UserID, @Name, @DOB, @Email, @JoinDate, @Phone)",
                new[]
                {
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@DOB", dob),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@JoinDate", joinDate),
                    new SqlParameter("@Phone", phone)
                });

            // ----- Success message -----
            lblMessage.Text = "Lecturer registered successfully!";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            // Clear the form (optional)
            txtName.Text = txtEmail.Text = txtPassword.Text = txtPhone.Text = "";
            txtDOB.Text = txtJoinDate.Text = "";
        }
    }
}