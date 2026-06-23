using System;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementSystem
{
    public partial class ManageProfile : System.Web.UI.Page
    {
        string connStr =
            ConfigurationManager.ConnectionStrings["AssignmentDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LecturerID"] == null)
            {
                Response.Redirect("LecturerLogin.aspx");
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        // ---------------- LOAD PROFILE ----------------
        private void LoadProfile()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"
                SELECT Lecturer_Name, Lecturer_Email, Lecturer_PhoneNumber,
                       Lecturer_Department, Lecturer_OfficeRoom
                FROM Lecturer
                WHERE LecturerID = @LecturerID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@LecturerID", Session["LecturerID"]);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                txtName.Text = reader["Lecturer_Name"].ToString();
                txtEmail.Text = reader["Lecturer_Email"].ToString();
                txtPhone.Text = reader["Lecturer_PhoneNumber"].ToString();
                txtDept.Text = reader["Lecturer_Department"].ToString();
                txtOffice.Text = reader["Lecturer_OfficeRoom"].ToString();
            }

            conn.Close();
        }

        // ---------------- UPDATE PROFILE ----------------
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connStr);
            //Validation
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblMsg.Text = "Name and Email are required.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                lblMsg.Text = "Invalid email format.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!string.IsNullOrEmpty(txtPhone.Text))
            {
                long temp;

                if (!long.TryParse(txtPhone.Text, out temp))
                {
                    lblMsg.Text = "Phone number must contain digits only.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }
            string query = @"
                UPDATE Lecturer
                SET Lecturer_Name = @Name,
                    Lecturer_Email = @Email,
                    Lecturer_PhoneNumber = @Phone,
                    Lecturer_Department = @Dept,
                    Lecturer_OfficeRoom = @Office
                WHERE LecturerID = @LecturerID";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Dept", txtDept.Text);
            cmd.Parameters.AddWithValue("@Office", txtOffice.Text);
            cmd.Parameters.AddWithValue("@LecturerID", Session["LecturerID"]);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            Session["FullName"] = txtName.Text.Trim();

            lblMsg.Text = "Profile updated successfully!";
            //Color Design
            lblMsg.ForeColor = System.Drawing.Color.Green;

        }
    }
}
