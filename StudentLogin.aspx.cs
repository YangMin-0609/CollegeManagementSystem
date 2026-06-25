using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    public partial class StudentLogin : System.Web.UI.Page
    {
        // Connection string matching your Web.config
        private string connStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CollegeManagemntDB;Integrated Security=True;Connect Timeout=30";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["StudentID"] != null)
                {
                    Response.Redirect("StudentDashboard.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"SELECT s.StudentID, s.UserID, s.Student_Name, s.Student_Email, 
                                            s.Student_EnrolmentStatus, u.User_Role
                                     FROM Student s
                                     INNER JOIN Users u ON s.UserID = u.UserID
                                     WHERE s.Student_Email = @Email";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Session["StudentID"] = dr["StudentID"].ToString();
                                Session["UserID"] = dr["UserID"].ToString();
                                Session["StudentName"] = dr["Student_Name"].ToString();
                                Session["StudentEmail"] = dr["Student_Email"].ToString();
                                Session["UserRole"] = dr["User_Role"].ToString();

                                Response.Redirect("StudentDashboard.aspx");
                            }
                            else
                            {
                                lblMessage.Text = "Invalid email! No student found with this email address.";
                                lblMessage.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                lblMessage.Text = "Database error: " + ex.Message;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.Visible = true;
            }
        }
    }
}