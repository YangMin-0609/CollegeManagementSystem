using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentManagementSystem
{
    public partial class AssessmentManagement : System.Web.UI.Page
    {
        string connStr =
        ConfigurationManager
        .ConnectionStrings["AssignmentDB"]
        .ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LecturerID"] == null)
            {
                Response.Redirect("LecturerLogin.aspx");
            }

            if (!IsPostBack)
            {
                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                string query = @"

            SELECT
                s.SubjectID AS CourseID,
                s.Subject_Name AS CourseName
            FROM Subject s
            WHERE s.Lecturer_Id = @LecturerID
            ORDER BY s.Subject_Name";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@LecturerID",
                    Session["LecturerID"]);

                conn.Open();

                ddlCourse.DataSource =
                    cmd.ExecuteReader();

                ddlCourse.DataTextField =
                    "CourseName";

                ddlCourse.DataValueField =
                    "CourseID";

                ddlCourse.DataBind();

                conn.Close();
            }

            if (ddlCourse.Items.Count > 0)
            {
                LoadStudents();
            }
        }

        protected void ddlCourse_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                string query = @"

            SELECT

                st.StudentID,
                st.Student_Name AS StudentName,

                ISNULL
                (
                    a.CourseworkMark,
                    0
                ) AS CourseworkMark,

                ISNULL
                (
                    a.FinalExamMark,
                    0
                ) AS FinalExamMark,

                ISNULL
                (
                    a.Marks,
                    0
                ) AS TotalMark,

                ISNULL
                (
                    a.Grade,
                    ''
                ) AS Grade

            FROM StudentEnrollment e
            INNER JOIN Student st ON e.StudentID = st.StudentID
            LEFT JOIN SubjectMarks a
              ON a.StudentID = st.StudentID
             AND a.SubjectID = e.SubjectID
            WHERE e.SubjectID = @SubjectID
              AND e.Status = 'Enrolled'
              AND EXISTS
              (
                  SELECT 1 FROM Subject sub
                  WHERE sub.SubjectID = e.SubjectID
                    AND sub.Lecturer_Id = @LecturerID
              )
            ORDER BY st.Student_Name";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@SubjectID",
                    ddlCourse.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@LecturerID",
                    Session["LecturerID"]);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                gvStudents.DataSource = dt;
                gvStudents.DataBind();
            }
        }

        protected void btnSaveDraft_Click(
            object sender,
            EventArgs e)
        {
            SaveAssessment(false);
        }

        protected void btnPublish_Click(
            object sender,
            EventArgs e)
        {
            SaveAssessment(true);
        }

        private void SaveAssessment(bool publish)
        {
            using (SqlConnection conn =
                new SqlConnection(connStr))
            {
                conn.Open();

                foreach (GridViewRow row in gvStudents.Rows)
                {
                    int studentID =
                        Convert.ToInt32(
                        row.Cells[0].Text);

                    TextBox txtCW =
                        (TextBox)
                        row.FindControl(
                        "txtCoursework");

                    TextBox txtFinal =
                        (TextBox)
                        row.FindControl(
                        "txtFinal");

                    decimal coursework;
                    decimal finalMark;

                    if (!decimal.TryParse(
                        txtCW.Text,
                        out coursework))
                    {
                        lblMessage.Text =
                            "Invalid Coursework Mark";
                        return;
                    }

                    if (!decimal.TryParse(
                        txtFinal.Text,
                        out finalMark))
                    {
                        lblMessage.Text =
                            "Invalid Final Exam Mark";
                        return;
                    }

                    if (coursework < 0 ||
                        coursework > 50)
                    {
                        lblMessage.Text =
                            "Coursework mark must be between 0 and 50";
                        return;
                    }

                    if (finalMark < 0 ||
                        finalMark > 50)
                    {
                        lblMessage.Text =
                            "Final Exam mark must be between 0 and 50";
                        return;
                    }

                    decimal total =
                        coursework + finalMark;

                    string grade;

                    if (total >= 80)
                        grade = "A";
                    else if (total >= 70)
                        grade = "B";
                    else if (total >= 60)
                        grade = "C";
                    else if (total >= 50)
                        grade = "D";
                    else
                        grade = "F";

                    decimal gpa = CalculateGpa(total);

                    string checkQuery = @"

                SELECT COUNT(*)

                FROM SubjectMarks

                WHERE StudentID=@StudentID
                AND SubjectID=@SubjectID";

                    SqlCommand checkCmd =
                        new SqlCommand(
                        checkQuery,
                        conn);

                    checkCmd.Parameters.AddWithValue(
                        "@StudentID",
                        studentID);

                    checkCmd.Parameters.AddWithValue(
                        "@SubjectID",
                        ddlCourse.SelectedValue);

                    int count =
                        Convert.ToInt32(
                        checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        string updateQuery = @"

                    UPDATE SubjectMarks

                    SET

                    CourseworkMark=@CW,
                    FinalExamMark=@Final,
                    Marks=@Total,
                    Grade=@Grade,
                    GradePoint=@GPA,
                    PublishStatus=@PublishStatus,
                    UserID=@UserID,
                    RecordedAt=GETDATE()

                    WHERE StudentID=@StudentID
                    AND SubjectID=@SubjectID";

                        SqlCommand updateCmd =
                            new SqlCommand(
                            updateQuery,
                            conn);

                        updateCmd.Parameters.AddWithValue(
                            "@CW",
                            coursework);

                        updateCmd.Parameters.AddWithValue(
                            "@Final",
                            finalMark);

                        updateCmd.Parameters.AddWithValue(
                            "@Total",
                            total);

                        updateCmd.Parameters.AddWithValue(
                            "@Grade",
                            grade);

                        updateCmd.Parameters.AddWithValue(
                            "@GPA",
                            gpa);

                        updateCmd.Parameters.AddWithValue(
                            "@PublishStatus",
                            publish);

                        updateCmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        updateCmd.Parameters.AddWithValue(
                            "@SubjectID",
                            ddlCourse.SelectedValue);

                        updateCmd.Parameters.AddWithValue(
                            "@UserID",
                            Session["UserID"]);

                        updateCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        string insertQuery = @"

                    INSERT INTO SubjectMarks
                    (
                        StudentID,
                        SubjectID,
                        UserID,
                        CourseworkMark,
                        FinalExamMark,
                        Marks,
                        Grade,
                        GradePoint,
                        PublishStatus,
                        RecordedAt
                    )

                    VALUES
                    (
                        @StudentID,
                        @SubjectID,
                        @UserID,
                        @CW,
                        @Final,
                        @Total,
                        @Grade,
                        @GPA,
                        @PublishStatus,
                        GETDATE()
                    )";

                        SqlCommand insertCmd =
                            new SqlCommand(
                            insertQuery,
                            conn);

                        insertCmd.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        insertCmd.Parameters.AddWithValue(
                            "@SubjectID",
                            ddlCourse.SelectedValue);

                        insertCmd.Parameters.AddWithValue(
                            "@UserID",
                            Session["UserID"]);

                        insertCmd.Parameters.AddWithValue(
                            "@CW",
                            coursework);

                        insertCmd.Parameters.AddWithValue(
                            "@Final",
                            finalMark);

                        insertCmd.Parameters.AddWithValue(
                            "@Total",
                            total);

                        insertCmd.Parameters.AddWithValue(
                            "@Grade",
                            grade);

                        insertCmd.Parameters.AddWithValue(
                            "@GPA",
                            gpa);

                        insertCmd.Parameters.AddWithValue(
                            "@PublishStatus",
                            publish);

                        insertCmd.ExecuteNonQuery();
                    }

                    UpdateCoursePerformance(conn, studentID);
                }

                conn.Close();
            }

            if (publish)
            {
                lblMessage.Text =
                    "Grades Published Successfully";
            }
            else
            {
                lblMessage.Text =
                    "Draft Saved Successfully";
            }

            LoadStudents();
        }

        private static decimal CalculateGpa(decimal total)
        {
            if (total >= 80) return 4.00m;
            if (total >= 70) return 3.00m;
            if (total >= 60) return 2.00m;
            if (total >= 50) return 1.00m;
            return 0.00m;
        }

        private void UpdateCoursePerformance(SqlConnection conn, int studentID)
        {
            string query = @"
                DECLARE @CourseID INT;
                SELECT @CourseID = CourseID
                FROM Subject
                WHERE SubjectID = @SubjectID;

                DECLARE @CGPA DECIMAL(3,2);
                SELECT @CGPA = ISNULL(AVG(a.GradePoint), 0)
                FROM SubjectMarks a
                INNER JOIN Subject s ON a.SubjectID = s.SubjectID
                WHERE a.StudentID = @StudentID
                  AND s.CourseID = @CourseID;

                IF EXISTS
                (
                    SELECT 1 FROM Performance
                    WHERE UserID = @UserID
                      AND CourseID = @CourseID
                      AND StudentID = @StudentID
                )
                    UPDATE Performance
                    SET CGPA = CONVERT(VARCHAR(20), @CGPA)
                    WHERE UserID = @UserID
                      AND CourseID = @CourseID
                      AND StudentID = @StudentID;
                ELSE
                    INSERT INTO Performance (UserID, CourseID, StudentID, CGPA)
                    VALUES (@UserID, @CourseID, @StudentID, CONVERT(VARCHAR(20), @CGPA));";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SubjectID", ddlCourse.SelectedValue);
            cmd.Parameters.AddWithValue("@StudentID", studentID);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
            cmd.ExecuteNonQuery();
        }
    }


}
