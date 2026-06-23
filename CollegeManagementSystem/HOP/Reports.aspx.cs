using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

namespace CollegeManagementSystem.HOP
{
    public partial class Reports : Page
    {
        private static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["CollegeDB"].ConnectionString; }
        }

        private DataTable Query(string sql, SqlParameter[] p = null)
        {
            using (var c = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, c))
            {
                if (p != null) cmd.Parameters.AddRange(p);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "HOP")
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                txtFromDate.Text = DateTime.Today.AddMonths(-12).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                LoadAllReports();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadAllReports();
        }

        DateTime GetFromDate()
        {
            DateTime d;
            return DateTime.TryParse(txtFromDate.Text, out d) ? d : DateTime.Today.AddYears(-10);
        }

        DateTime GetToDate()
        {
            DateTime d;
            return DateTime.TryParse(txtToDate.Text, out d) ? d : DateTime.Today;
        }

        void LoadAllReports()
        {
            gvEnrolment.DataSource = GetEnrolmentReport();
            gvEnrolment.DataBind();

            gvLowPerf.DataSource = GetPerformanceReport();
            gvLowPerf.DataBind();

            gvAttendanceSummary.DataSource = GetAttendanceReport();
            gvAttendanceSummary.DataBind();
        }

        DataTable GetEnrolmentReport()
        {
            return Query(
                @"SELECT Student_Name, Student_Email, Student_EnrolmentYear,
                  CASE Student_EnrolmentStatus WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                  FROM Student
                  WHERE Student_EnrolmentYear BETWEEN @From AND @To
                  ORDER BY Student_EnrolmentYear DESC",
                new SqlParameter[] {
                    new SqlParameter("@From", GetFromDate()),
                    new SqlParameter("@To", GetToDate())
                });
        }

        DataTable GetPerformanceReport()
        {
            DataTable raw = Query(
                @"SELECT s.Student_Name, c.Course_Name, p.CGPA
                  FROM Performance p
                  JOIN Student s ON p.StudentID = s.StudentID
                  JOIN Course c ON p.CourseID = c.CourseID");
            DataTable lowPerf = raw.Clone();
            foreach (DataRow row in raw.Rows)
            {
                double cgpa;
                if (double.TryParse(row["CGPA"].ToString(), out cgpa) && cgpa < 2.0)
                    lowPerf.ImportRow(row);
            }
            return lowPerf;
        }

        DataTable GetAttendanceReport()
        {
            DataTable raw = Query(
                @"SELECT s.StudentID, s.Student_Name, a.Attendence, a.AttendenceDate
                  FROM Attendence a JOIN Student s ON a.StudentID = s.StudentID
                  WHERE a.AttendenceDate BETWEEN @From AND @To",
                new SqlParameter[] {
                    new SqlParameter("@From", GetFromDate()),
                    new SqlParameter("@To", GetToDate())
                });

            DataTable result = new DataTable();
            result.Columns.Add("Student_Name", typeof(string));
            result.Columns.Add("TotalDays", typeof(int));
            result.Columns.Add("PresentDays", typeof(int));
            result.Columns.Add("AttendanceRate", typeof(string));

            var grouped = new System.Collections.Generic.Dictionary<int, NameCount>();
            foreach (DataRow row in raw.Rows)
            {
                int sid = Convert.ToInt32(row["StudentID"]);
                string name = row["Student_Name"].ToString();
                bool present = Convert.ToBoolean(row["Attendence"]);
                if (!grouped.ContainsKey(sid))
                    grouped[sid] = new NameCount { Name = name, Present = 0, Total = 0 };
                grouped[sid].Total++;
                if (present) grouped[sid].Present++;
            }

            foreach (var kvp in grouped.Values)
            {
                DataRow r = result.NewRow();
                r["Student_Name"] = kvp.Name;
                r["TotalDays"] = kvp.Total;
                r["PresentDays"] = kvp.Present;
                r["AttendanceRate"] = kvp.Total > 0 ? Math.Round((kvp.Present * 100.0) / kvp.Total, 1).ToString() : "0";
                result.Rows.Add(r);
            }
            return result;
        }

        class NameCount
        {
            public string Name;
            public int Present;
            public int Total;
        }

        void ExportCsv(DataTable dt, string fileName)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append(dt.Columns[i].ColumnName);
                sb.Append(i < dt.Columns.Count - 1 ? "," : "\n");
            }
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = row[i] == null ? "" : row[i].ToString().Replace(",", " ");
                    sb.Append(value);
                    sb.Append(i < dt.Columns.Count - 1 ? "," : "\n");
                }
            }
            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.Write(sb.ToString());
            Response.End();
        }

        void ExportExcel(DataTable dt, string fileName, string reportTitle)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head><meta charset=\"utf-8\" /></head><body>");
            sb.Append("<h3>").Append(reportTitle).Append("</h3>");
            sb.Append("<table border='1'><tr>");
            foreach (DataColumn col in dt.Columns)
                sb.Append("<th>").Append(col.ColumnName).Append("</th>");
            sb.Append("</tr>");
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn col in dt.Columns)
                    sb.Append("<td>").Append(row[col] == null ? "" : row[col].ToString()).Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table></body></html>");
            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.Write(sb.ToString());
            Response.End();
        }

        void ExportPdfFriendly(DataTable dt, string fileName, string reportTitle)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head><meta charset=\"utf-8\" /><title>").Append(reportTitle).Append("</title>");
            sb.Append("<style>table{width:100%;border-collapse:collapse;}th,td{border:1px solid #333;padding:6px;text-align:left;}h2{font-family:Arial;}</style>");
            sb.Append("</head><body>");
            sb.Append("<h2>").Append(reportTitle).Append("</h2>");
            sb.Append("<p>Generated: ").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).Append("</p>");
            sb.Append("<table><tr>");
            foreach (DataColumn col in dt.Columns)
                sb.Append("<th>").Append(col.ColumnName).Append("</th>");
            sb.Append("</tr>");
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn col in dt.Columns)
                    sb.Append("<td>").Append(row[col] == null ? "" : row[col].ToString()).Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table>");
            sb.Append("<script>window.onload = function(){ window.print(); };</script>");
            sb.Append("</body></html>");
            Response.Clear();
            Response.ContentType = "text/html";
            Response.Write(sb.ToString());
            Response.End();
        }

        protected void btnExportEnrolment_Click(object sender, EventArgs e) { ExportCsv(GetEnrolmentReport(), "EnrolmentReport.csv"); }
        protected void btnExportEnrolmentExcel_Click(object sender, EventArgs e) { ExportExcel(GetEnrolmentReport(), "EnrolmentReport.xls", "Student Enrolment Report"); }
        protected void btnExportEnrolmentPdf_Click(object sender, EventArgs e) { ExportPdfFriendly(GetEnrolmentReport(), "EnrolmentReport.pdf", "Student Enrolment Report"); }
        protected void btnExportPerfExcel_Click(object sender, EventArgs e) { ExportExcel(GetPerformanceReport(), "PerformanceReport.xls", "Student Performance Report"); }
        protected void btnExportPerfPdf_Click(object sender, EventArgs e) { ExportPdfFriendly(GetPerformanceReport(), "PerformanceReport.pdf", "Student Performance Report"); }
        protected void btnExportAttendanceExcel_Click(object sender, EventArgs e) { ExportExcel(GetAttendanceReport(), "AttendanceReport.xls", "Attendance Summary Report"); }
        protected void btnExportAttendancePdf_Click(object sender, EventArgs e) { ExportPdfFriendly(GetAttendanceReport(), "AttendanceReport.pdf", "Attendance Summary Report"); }
        protected void btnExportPerf_Click(object sender, EventArgs e) { ExportCsv(GetPerformanceReport(), "PerformanceReport.csv"); }
        protected void btnExportAttendance_Click(object sender, EventArgs e) { ExportCsv(GetAttendanceReport(), "AttendanceReport.csv"); }
    }
}