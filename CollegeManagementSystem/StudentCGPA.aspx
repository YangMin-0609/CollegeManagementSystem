﻿<%@ Page Title="My CGPA" Language="C#" AutoEventWireup="true" %>
<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.Collections.Generic" %>
<%@ Import Namespace="System.Linq" %>
<%@ Import Namespace="System.Globalization" %>

<script runat="server">
    string courseLabelsJson = "[]";
    string cgpaValuesJson = "[]";
    decimal overallCgpa = 0;
    bool hasData = true;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int studentId = Session["StudentId"] != null ? Convert.ToInt32(Session["StudentId"]) : 1;

            string connStr = ConfigurationManager.ConnectionStrings["CollegeDB"].ConnectionString;
            
            Dictionary<string, List<decimal>> byCourse = new Dictionary<string, List<decimal>>();
            List<decimal> allPoints = new List<decimal>();

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT c.Course_Name, sm.GradePoint
                FROM SubjectMarks sm
                INNER JOIN Subject sub ON sm.SubjectID = sub.SubjectID
                INNER JOIN Course c ON sub.CourseID = c.CourseID
                WHERE sm.StudentID = @StudentId", conn))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string courseName = reader["Course_Name"].ToString();
                        decimal gradePoint = Convert.ToDecimal(reader["GradePoint"]);

                        if (!byCourse.ContainsKey(courseName))
                            byCourse[courseName] = new List<decimal>();

                        byCourse[courseName].Add(gradePoint);
                        allPoints.Add(gradePoint);
                    }
                }
            }

            hasData = allPoints.Count > 0;

            if (hasData)
            {
                overallCgpa = Math.Round(allPoints.Sum() / allPoints.Count, 2);

                List<string> labels = new List<string>();
                List<decimal> values = new List<decimal>();

                foreach (var kv in byCourse)
                {
                    decimal courseCgpa = Math.Round(kv.Value.Sum() / kv.Value.Count, 2);
                    labels.Add(kv.Key);
                    values.Add(courseCgpa);

                    UpsertPerformance(connStr, studentId, kv.Key, courseCgpa);
                }

                courseLabelsJson = "[" + string.Join(",", labels.Select(l => "\"" + l.Replace("\"", "") + "\"")) + "]";
                cgpaValuesJson = "[" + string.Join(",", values.Select(v => v.ToString(CultureInfo.InvariantCulture))) + "]";
            }
        }
    }

    void UpsertPerformance(string connStr, int studentId, string courseName, decimal cgpa)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            int courseId = 0;
            using (SqlCommand cmd = new SqlCommand("SELECT CourseID FROM Course WHERE Course_Name = @CourseName", conn))
            {
                cmd.Parameters.AddWithValue("@CourseName", courseName);
                object result = cmd.ExecuteScalar();
                if (result == null) return;
                courseId = Convert.ToInt32(result);
            }

            int userId = 0;
            using (SqlCommand cmd = new SqlCommand("SELECT UserID FROM Student WHERE StudentID = @StudentId", conn))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                object result = cmd.ExecuteScalar();
                if (result == null) return;
                userId = Convert.ToInt32(result);
            }

            string cgpaStr = cgpa.ToString(CultureInfo.InvariantCulture);

            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Performance WHERE StudentID = @StudentId AND CourseID = @CourseId", conn))
            {
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@CourseId", courseId);
                int exists = Convert.ToInt32(cmd.ExecuteScalar());

                if (exists > 0)
                {
                    using (SqlCommand upd = new SqlCommand("UPDATE Performance SET CGPA = @Cgpa WHERE StudentID = @StudentId AND CourseID = @CourseId", conn))
                    {
                        upd.Parameters.AddWithValue("@Cgpa", cgpaStr);
                        upd.Parameters.AddWithValue("@StudentId", studentId);
                        upd.Parameters.AddWithValue("@CourseId", courseId);
                        upd.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlCommand ins = new SqlCommand("INSERT INTO Performance (UserID, CourseID, StudentID, CGPA) VALUES (@UserId, @CourseId, @StudentId, @Cgpa)", conn))
                    {
                        ins.Parameters.AddWithValue("@UserId", userId);
                        ins.Parameters.AddWithValue("@CourseId", courseId);
                        ins.Parameters.AddWithValue("@StudentId", studentId);
                        ins.Parameters.AddWithValue("@Cgpa", cgpaStr);
                        ins.ExecuteNonQuery();
                    }
                }
            }
        }
    }
</script>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>My CGPA</title>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>My Academic Performance</h2>

            <% if (hasData) { %>
            <p><strong>Overall CGPA:</strong> <%= overallCgpa.ToString("0.00") %></p>
            <canvas id="cgpaChart" width="600" height="350"></canvas>
            <% } else { %>
            <p>No performance records found for this student yet.</p>
            <% } %>
        </div>
    </form>

    <% if (hasData) { %>
    <script>
        var ctx = document.getElementById('cgpaChart').getContext('2d');
        new Chart(ctx, {
            type: 'bar',
            data: {
                labels: <%= courseLabelsJson %>,
                datasets: [{
                    label: 'CGPA',
                    data: <%= cgpaValuesJson %>
                }]
            }
        });
    </script>
    <% } %>
</body>
</html>