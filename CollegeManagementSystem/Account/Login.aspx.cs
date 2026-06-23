using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Security;

namespace CollegeManagementSystem.Account
{
    public partial class Login : System.Web.UI.Page
    {
        private static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["CollegeDB"].ConnectionString; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["logout"] == "1")
            {
                FormsAuthentication.SignOut();
                Session.Clear();
            }

            if (!IsPostBack && Request.QueryString["access"] == "denied")
            {
                ShowError("You are not authorised to access that page.");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email == "" || password == "")
            {
                ShowError("Email and password are required.");
                return;
            }

            try
            {
                DataTable user = Query(
                    @"SELECT UserID, User_Role, PasswordHash
                      FROM Users
                      WHERE Email = @Email AND IsActive = 1",
                    new SqlParameter("@Email", email));

                if (user.Rows.Count == 0)
                {
                    ShowError("Invalid email or password.");
                    return;
                }

                DataRow row = user.Rows[0];
                if (HashPassword(password) != row["PasswordHash"].ToString())
                {
                    ShowError("Invalid email or password.");
                    return;
                }

                int userID = Convert.ToInt32(row["UserID"]);
                string role = row["User_Role"].ToString();

                Session["UserID"] = userID;
                Session["UserRole"] = role;
                FormsAuthentication.SetAuthCookie(email, false);

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "UPDATE Users SET LastLogin = GETDATE() WHERE UserID = @UserID", connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                if (role == "HOP" || role == "Admin")
                {
                    Response.Redirect("~/HOP/Dashboard.aspx");
                }
                else if (role == "Lecturer")
                {
                    DataTable lecturer = Query(
                        "SELECT LecturerID, Lecturer_Name FROM Lecturer WHERE UserID = @UserID",
                        new SqlParameter("@UserID", userID));

                    if (lecturer.Rows.Count == 0)
                    {
                        FormsAuthentication.SignOut();
                        Session.Clear();
                        ShowError("Lecturer profile was not found.");
                        return;
                    }

                    Session["LecturerID"] = lecturer.Rows[0]["LecturerID"].ToString();
                    Session["FullName"] = lecturer.Rows[0]["Lecturer_Name"].ToString();
                    Response.Redirect("~/Lecturer/LecturerDashboard.aspx");
                }
                else if (role == "Student")
                {
                    DataTable student = Query(
                        @"SELECT StudentID, Student_Name, Student_Email
                          FROM Student
                          WHERE UserID = @UserID AND Student_EnrolmentStatus = 1",
                        new SqlParameter("@UserID", userID));

                    if (student.Rows.Count == 0)
                    {
                        FormsAuthentication.SignOut();
                        Session.Clear();
                        ShowError("Active student profile was not found.");
                        return;
                    }

                    Session["StudentID"] = student.Rows[0]["StudentID"].ToString();
                    Session["StudentName"] = student.Rows[0]["Student_Name"].ToString();
                    Session["StudentEmail"] = student.Rows[0]["Student_Email"].ToString();
                    Response.Redirect("~/StudentDashboard.aspx");
                }
                else
                {
                    FormsAuthentication.SignOut();
                    Session.Clear();
                    ShowError("Unknown user role.");
                }
            }
            catch (SqlException)
            {
                ShowError("Unable to connect to SIMSDB. Please check Web.config and the database setup.");
            }
        }

        private static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                DataTable table = new DataTable();
                new SqlDataAdapter(command).Fill(table);
                return table;
            }
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
