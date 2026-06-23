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
    public partial class RegisterStudent : System.Web.UI.Page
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

        private string Hash(string pwd) => Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(pwd)));

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                lblMessage.Text = "All fields are required.";
                return;
            }

            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            DateTime dob = DateTime.Parse(txtDOB.Text);
            string phone = txtPhone.Text;
            DateTime enrolYear = DateTime.Parse(txtEnrolYear.Text);

            string hash = Hash(password);

            int userId = Convert.ToInt32(DB.Scalar(
                "INSERT INTO Users (User_Role, Email, PasswordHash, IsActive, CreatedAt) VALUES ('Student', @Email, @Hash, 1, GETDATE()); SELECT SCOPE_IDENTITY();",
                new[] { new SqlParameter("@Email", email), new SqlParameter("@Hash", hash) }));

            DB.NonQuery(
                "INSERT INTO Student (UserID, Student_Name, Student_DOB, Student_Email, Student_PhoneNumber, Student_EnrolmentYear, Student_EnrolmentStatus) VALUES (@UserID, @Name, @DOB, @Email, @Phone, @EnrolYear, 1)",
                new[]
                {
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@DOB", dob),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@EnrolYear", enrolYear)
                });

            lblMessage.Text = "Student registered successfully!";
            txtName.Text = txtEmail.Text = txtPassword.Text = txtPhone.Text = "";
        }
    }
}