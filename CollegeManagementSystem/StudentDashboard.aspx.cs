using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Security;
using System.Linq;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        string connStr = ConfigurationManager
            .ConnectionStrings["CollegeDBConnectionString"]
            .ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["StudentID"] == null)
            {
                FormsAuthentication.SignOut();
                Response.Redirect("~/Account/Login.aspx");
            }

            if (!IsPostBack)
            {
                lblStudentName.Text = Session["StudentName"].ToString();
                LoadProfile();
                LoadEnrolledCourses();
                LoadAvailableCourses();
                LoadAttendance();
                LoadResults();
                LoadPerformanceHistory();
                LoadNotifications();
                CheckRegistrationPeriod();
            }
        }

        protected void LoadProfile()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"SELECT Student_Name, Student_Email, Student_PhoneNumber, 
                                    Student_EnrolmentYear, Student_EnrolmentStatus
                             FROM Student WHERE StudentID = @StudentID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", Session["StudentID"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvProfile.DataSource = dt;
            gvProfile.DataBind();
        }

        protected void LoadEnrolledCourses()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"SELECT c.CourseID, c.Course_Name
                             FROM CourseManagement cm
                             INNER JOIN Course c ON cm.CourseID = c.CourseID
                             WHERE cm.UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvEnrolledCourses.DataSource = dt;
            gvEnrolledCourses.DataBind();
            gvMyCourses.DataSource = dt;
            gvMyCourses.DataBind();
        }

        protected void LoadAvailableCourses()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"SELECT CourseID, Course_Name 
                             FROM Course 
                             WHERE CourseID NOT IN (
                                 SELECT CourseID FROM CourseManagement WHERE UserID = @UserID
                             )";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvAvailableCourses.DataSource = dt;
            gvAvailableCourses.DataBind();
        }

        protected void LoadAttendance()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"SELECT AttendenceDate, Attendence 
                             FROM ATTENDENCE 
                             WHERE StudentID = @StudentID 
                             ORDER BY AttendenceDate DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", Session["StudentID"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvAttendance.DataSource = dt;
            gvAttendance.DataBind();

            if (dt.Rows.Count > 0)
            {
                int total = dt.Rows.Count;
                int present = dt.AsEnumerable().Count(row => Convert.ToBoolean(row["Attendence"]));
                double percentage = (double)present / total * 100;
                lblAttendanceSummary.Text = $"Total Classes: {total} | Present: {present} | Absent: {total - present} | Percentage: {percentage:F2}%";
            }
            else
            {
                lblAttendanceSummary.Text = "No attendance records found";
            }
        }

        protected void LoadResults()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"SELECT p.CGPA, c.Course_Name
                             FROM Performance p
                             INNER JOIN Course c ON p.CourseID = c.CourseID
                             WHERE p.StudentID = @StudentID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", Session["StudentID"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvResults.DataSource = dt;
            gvResults.DataBind();
        }

        protected void LoadPerformanceHistory()
        {
            SqlConnection conn = new SqlConnection(connStr);

            string query = @"SELECT p.CGPA, c.Course_Name
                             FROM Performance p
                             INNER JOIN Course c ON p.CourseID = c.CourseID
                             WHERE p.StudentID = @StudentID
                             ORDER BY p.PerformanceID DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", Session["StudentID"]);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvPerformanceHistory.DataSource = dt;
            gvPerformanceHistory.DataBind();

            if (dt.Rows.Count > 0)
            {
                double avgCGPA = dt.AsEnumerable().Average(row => Convert.ToDouble(row["CGPA"]));
                double highestCGPA = dt.AsEnumerable().Max(row => Convert.ToDouble(row["CGPA"]));

                lblAvgCGPA.Text = avgCGPA.ToString("F2");
                lblHighestCGPA.Text = highestCGPA.ToString("F2");

                if (avgCGPA >= 3.5)
                    lblOverallPerformance.Text = "Excellent";
                else if (avgCGPA >= 3.0)
                    lblOverallPerformance.Text = "Good";
                else if (avgCGPA >= 2.5)
                    lblOverallPerformance.Text = "Satisfactory";
                else if (avgCGPA >= 2.0)
                    lblOverallPerformance.Text = "Pass";
                else
                    lblOverallPerformance.Text = "Need Improvement";
            }
        }

        protected void LoadNotifications()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Title");
            dt.Columns.Add("Message");
            dt.Columns.Add("NotificationDate");

            dt.Rows.Add("Welcome Message", $"Welcome back {Session["StudentName"]}!", DateTime.Now);

            try
            {
                using (SqlConnection announcementConn = new SqlConnection(connStr))
                {
                    string announcementQuery = @"
                        SELECT Title,
                               COALESCE(NULLIF(Content, ''), Message) AS Message,
                               CreatedDate AS NotificationDate
                        FROM Announcement
                        WHERE (TargetRole = 'Student' OR TargetRole = 'All')
                        ORDER BY CreatedDate DESC";

                    SqlCommand announcementCmd = new SqlCommand(announcementQuery, announcementConn);
                    SqlDataAdapter announcementDa = new SqlDataAdapter(announcementCmd);
                    DataTable announcementDt = new DataTable();
                    announcementDa.Fill(announcementDt);

                    foreach (DataRow row in announcementDt.Rows)
                    {
                        dt.Rows.Add(
                            row["Title"].ToString(),
                            row["Message"].ToString(),
                            Convert.ToDateTime(row["NotificationDate"]));
                    }
                }
            }
            catch
            {
                // Keep student dashboard working even if the Announcement table is not available.
            }

            SqlConnection conn = new SqlConnection(connStr);
            string query = "SELECT COUNT(*) FROM ATTENDENCE WHERE StudentID = @StudentID AND Attendence = 0";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", Session["StudentID"]);
            conn.Open();
            int absences = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();

            if (absences > 0)
            {
                dt.Rows.Add("Attendance Alert", $"You have {absences} absences recorded. Please maintain regular attendance.", DateTime.Now.AddHours(-2));
            }

            dt.Rows.Add("Registration Info", "Course registration period: January - June", DateTime.Now.AddDays(-3));

            rptNotifications.DataSource = dt;
            rptNotifications.DataBind();
        }

        protected void CheckRegistrationPeriod()
        {
            DateTime currentDate = DateTime.Now;
            bool isRegistrationOpen = currentDate.Month >= 1 && currentDate.Month <= 6;

            if (isRegistrationOpen)
            {
                lblRegistrationPeriod.Text = "✓ Registration is currently OPEN (January - June)";
                lblRegistrationPeriod.CssClass = "alert alert-success";
            }
            else
            {
                lblRegistrationPeriod.Text = "✗ Registration is currently CLOSED. Registration period: January - June";
                lblRegistrationPeriod.CssClass = "alert alert-danger";
            }
        }

        protected void btnRegisterCourse_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int courseId = Convert.ToInt32(btn.CommandArgument);

            SqlConnection conn = new SqlConnection(connStr);
            string query = @"INSERT INTO CourseManagement (CourseID, UserID) VALUES (@CourseID, @UserID)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseID", courseId);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            lblRegMessage.Text = "Course registered successfully!";
            lblRegMessage.ForeColor = System.Drawing.Color.Green;

            LoadEnrolledCourses();
            LoadAvailableCourses();
        }

        protected void btnDropCourse_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int courseId = Convert.ToInt32(btn.CommandArgument);

            SqlConnection conn = new SqlConnection(connStr);
            string query = @"DELETE FROM CourseManagement WHERE CourseID = @CourseID AND UserID = @UserID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CourseID", courseId);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            lblRegMessage.Text = "Course dropped successfully!";
            lblRegMessage.ForeColor = System.Drawing.Color.Red;

            LoadEnrolledCourses();
            LoadAvailableCourses();
        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Response.Redirect("~/Account/Login.aspx");
        }

        protected string GetPerformance(string cgpa)
        {
            double value = Convert.ToDouble(cgpa);
            if (value >= 3.5) return "Excellent";
            if (value >= 3.0) return "Good";
            if (value >= 2.5) return "Satisfactory";
            if (value >= 2.0) return "Pass";
            return "Needs Improvement";
        }

        protected string GetPerformanceClass(string cgpa)
        {
            double value = Convert.ToDouble(cgpa);
            if (value >= 3.5) return "badge bg-success";
            if (value >= 3.0) return "badge bg-info";
            if (value >= 2.5) return "badge bg-warning";
            if (value >= 2.0) return "badge bg-secondary";
            return "badge bg-danger";
        }

        protected void btnGoToPayment_Click(object sender, EventArgs e)
        {
            // Redirect to your payment webpage
            // Replace "PaymentWebPage.aspx" with your actual payment page URL
            Response.Redirect("AddPayment.aspx");
        }


        protected string GetProgressBarClass(string cgpa)
        {
            double value = Convert.ToDouble(cgpa);
            if (value >= 3.5) return "bg-success";
            if (value >= 3.0) return "bg-info";
            if (value >= 2.5) return "bg-warning";
            return "bg-danger";
        }
    }
}
