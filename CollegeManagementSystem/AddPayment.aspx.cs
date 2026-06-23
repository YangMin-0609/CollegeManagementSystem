using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace YourNamespace
{
    public partial class AddPayment : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CollegeDBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents();
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // ✅ Uses the correct column: Student_Name
                    string query = "SELECT StudentID, Student_Name AS FullName FROM Student ORDER BY Student_Name";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlStudent.DataSource = reader;
                    ddlStudent.DataTextField = "FullName";
                    ddlStudent.DataValueField = "StudentID";
                    ddlStudent.DataBind();
                }
            }
            catch (Exception ex)
            {
                string errorDetail = ex.Message;
                if (ex.InnerException != null)
                    errorDetail += " | Inner: " + ex.InnerException.Message;
                ShowMessage("❌ Database connection error: " + errorDetail, "error");
            }
        }

        protected void btnSubmitAndPay_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                int studentId = Convert.ToInt32(ddlStudent.SelectedValue);
                int amount = Convert.ToInt32(txtAmount.Text);
                DateTime paymentDate = Convert.ToDateTime(txtDate.Text);
                string method = txtMethod.Text.Trim();
                bool isPaid = chkStatus.Checked;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // ✅ Uses "Amount" (not "Ammount") as per your Payment table
                    string insertSql = @"
                        INSERT INTO Payment (StudentID, Amount, PaymentDate, PaymentMethod, PaymentStatus)
                        VALUES (@StudentID, @Amount, @PaymentDate, @PaymentMethod, @PaymentStatus)";

                    SqlCommand cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@PaymentDate", paymentDate);
                    cmd.Parameters.AddWithValue("@PaymentMethod", method);
                    cmd.Parameters.AddWithValue("@PaymentStatus", isPaid);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        ShowMessage("✅ Payment saved successfully! Now redirecting to Stripe...", "success");
                        string stripeUrl = "https://buy.stripe.com/14A00c0b93Iab7m1SUgjC0g";
                        string script = $"window.open('{stripeUrl}','_blank');";
                        ClientScript.RegisterStartupScript(this.GetType(), "OpenStripe", script, true);
                    }
                    else
                    {
                        ShowMessage("❌ No record was inserted. Please try again.", "error");
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key violation
                    ShowMessage("❌ Error: The selected student does not exist in the database.", "error");
                else
                    ShowMessage("❌ Database error: " + sqlEx.Message, "error");
            }
            catch (Exception ex)
            {
                ShowMessage("❌ An error occurred: " + ex.Message, "error");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/StudentDashboard.aspx");
        }

        private void ShowMessage(string text, string type)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = "message " + type;
        }
    }
}
