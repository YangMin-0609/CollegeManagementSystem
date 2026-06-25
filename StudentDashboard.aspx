<%@ Page Title="Student Dashboard" Language="C#" AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="StudentManagementSystem.StudentDashboard" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Dashboard - Student Management System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" />
    <style>
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f6f9; }
        .sidebar { min-height: 100vh; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); }
        .sidebar .nav-link { color: white; padding: 15px 20px; margin: 5px 0; border-radius: 10px; }
        .sidebar .nav-link:hover { background-color: rgba(255,255,255,0.2); }
        .sidebar .nav-link.active { background-color: rgba(255,255,255,0.3); }
        .content { padding: 20px; }
        .card { border: none; border-radius: 15px; box-shadow: 0 0 20px rgba(0,0,0,0.08); margin-bottom: 20px; }
        .card-header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; border-radius: 15px 15px 0 0 !important; }
        .welcome-header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 15px; margin-bottom: 20px; }
        .stats-card { background: white; border-radius: 15px; padding: 20px; text-align: center; box-shadow: 0 0 20px rgba(0,0,0,0.08); }
        .attendance-present { color: #28a745; font-weight: bold; }
        .attendance-absent { color: #dc3545; font-weight: bold; }
        .progress { height: 25px; border-radius: 15px; }
        .badge { font-size: 12px; padding: 5px 10px; border-radius: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        
        <div class="container-fluid">
            <div class="row">
                <!-- Sidebar -->
                <div class="col-md-2 p-0 sidebar">
                    <div class="text-center p-4">
                        <i class="fas fa-user-graduate fa-3x text-white"></i>
                        <h5 class="text-white mt-2">Student Portal</h5>
                    </div>
                    <div class="nav flex-column nav-pills" id="v-pills-tab" role="tablist">
                        <a class="nav-link active" data-bs-toggle="pill" href="#profile">Profile & Courses</a>
                        <a class="nav-link" data-bs-toggle="pill" href="#registration">Course Registration</a>
                        <a class="nav-link" data-bs-toggle="pill" href="#attendance">Attendance</a>
                        <a class="nav-link" data-bs-toggle="pill" href="#results">Academic Results</a>
                        <a class="nav-link" data-bs-toggle="pill" href="#history">Academic History</a>
                        <a class="nav-link" href="PaymentWebPage.aspx" target="_blank">
                              <i class="fas fa-credit-card"></i> Make Payment
                        </a>
                        <a class="nav-link" data-bs-toggle="pill" href="#notifications">Notifications</a>
                        <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="nav-link text-start border-0 bg-transparent" OnClick="btnLogout_Click" />
                    </div>
                </div>
                
                <!-- Content Area -->
                <div class="col-md-10 content">
                    <div class="welcome-header">
                        <h3>Welcome, <asp:Label ID="lblStudentName" runat="server"></asp:Label></h3>
                        <p class="mb-0">Student Dashboard</p>
                    </div>
                    
                    <div class="tab-content">
                        <!-- Profile Tab -->
                        <div class="tab-pane fade show active" id="profile">
                            <div class="card">
                                <div class="card-header"><h5><i class="fas fa-user"></i> Personal Information</h5></div>
                                <div class="card-body">
                                    <asp:GridView ID="gvProfile" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField DataField="Student_Name" HeaderText="Full Name" />
                                            <asp:BoundField DataField="Student_Email" HeaderText="Email" />
                                            <asp:BoundField DataField="Student_PhoneNumber" HeaderText="Phone Number" />
                                            <asp:BoundField DataField="Student_EnrolmentYear" HeaderText="Enrollment Year" />
                                            <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus" runat="server" CssClass='<%# Convert.ToBoolean(Eval("Student_EnrolmentStatus")) ? "badge bg-success" : "badge bg-danger" %>'
                                                        Text='<%# Convert.ToBoolean(Eval("Student_EnrolmentStatus")) ? "Active" : "Inactive" %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    
                                    <h5 class="mt-4"><i class="fas fa-book"></i> Enrolled Courses</h5>
                                    <asp:GridView ID="gvEnrolledCourses" runat="server" CssClass="table table-striped" AutoGenerateColumns="false"
                                        EmptyDataText="No courses enrolled">
                                        <Columns>
                                            <asp:BoundField DataField="CourseID" HeaderText="Course ID" />
                                            <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        
                        <!-- Registration Tab -->
                        <div class="tab-pane fade" id="registration">
                            <div class="card">
                                <div class="card-header"><h5><i class="fas fa-shopping-cart"></i> Course Registration</h5></div>
                                <div class="card-body">
                                    <div class="alert alert-info">
                                        <asp:Label ID="lblRegistrationPeriod" runat="server"></asp:Label>
                                    </div>
                                    
                                    <div class="row">
                                        <div class="col-md-6">
                                            <h5>Available Courses</h5>
                                            <asp:GridView ID="gvAvailableCourses" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false"
                                                DataKeyNames="CourseID" EmptyDataText="No courses available">
                                                <Columns>
                                                    <asp:BoundField DataField="CourseID" HeaderText="ID" />
                                                    <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-success btn-sm"
                                                                CommandArgument='<%# Eval("CourseID") %>' OnClick="btnRegisterCourse_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div class="col-md-6">
                                            <h5>My Enrolled Courses</h5>
                                            <asp:GridView ID="gvMyCourses" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false"
                                                DataKeyNames="CourseID" EmptyDataText="No courses enrolled">
                                                <Columns>
                                                    <asp:BoundField DataField="CourseID" HeaderText="ID" />
                                                    <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Button ID="btnDrop" runat="server" Text="Drop" CssClass="btn btn-danger btn-sm"
                                                                CommandArgument='<%# Eval("CourseID") %>' OnClick="btnDropCourse_Click"
                                                                OnClientClick="return confirm('Are you sure you want to drop this course?');" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <asp:Label ID="lblRegMessage" runat="server" CssClass="mt-3"></asp:Label>
                                </div>
                            </div>
                        </div>
                        
                        <!-- Attendance Tab -->
                        <div class="tab-pane fade" id="attendance">
                            <div class="card">
                                <div class="card-header"><h5><i class="fas fa-calendar-check"></i> Attendance Records</h5></div>
                                <div class="card-body">
                                    <asp:GridView ID="gvAttendance" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false"
                                        EmptyDataText="No attendance records found">
                                        <Columns>
                                            <asp:BoundField DataField="AttendenceDate" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" />
                                            <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus" runat="server" 
                                                        CssClass='<%# Convert.ToBoolean(Eval("Attendence")) ? "attendance-present" : "attendance-absent" %>'
                                                        Text='<%# Convert.ToBoolean(Eval("Attendence")) ? "Present" : "Absent" %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    
                                    <div class="mt-3 stats-card">
                                        <i class="fas fa-chart-pie"></i>
                                        <h5>Attendance Summary</h5>
                                        <asp:Label ID="lblAttendanceSummary" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <!-- Results Tab -->
                        <div class="tab-pane fade" id="results">
                            <div class="card">
                                <div class="card-header"><h5><i class="fas fa-chart-line"></i> Academic Results</h5></div>
                                <div class="card-body">
                                    <asp:GridView ID="gvResults" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false"
                                        EmptyDataText="No results available">
                                        <Columns>
                                            <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
                                            <asp:BoundField DataField="CGPA" HeaderText="CGPA" />
                                            <asp:TemplateField HeaderText="Performance">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPerformance" runat="server" Text='<%# GetPerformance(Eval("CGPA").ToString()) %>'
                                                        CssClass='<%# GetPerformanceClass(Eval("CGPA").ToString()) %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        
                        <!-- History Tab -->
                        <div class="tab-pane fade" id="history">
                            <div class="card">
                                <div class="card-header"><h5><i class="fas fa-history"></i> Academic History</h5></div>
                                <div class="card-body">
                                    <asp:GridView ID="gvPerformanceHistory" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false"
                                        EmptyDataText="No history available">
                                        <Columns>
                                            <asp:BoundField DataField="Course_Name" HeaderText="Course Name" />
                                            <asp:BoundField DataField="CGPA" HeaderText="CGPA" />
                                            <asp:TemplateField HeaderText="Percentage">
                                                <ItemTemplate>
                                                    <div class="progress">
                                                        <div class="progress-bar <%# GetProgressBarClass(Eval("CGPA").ToString()) %>" 
                                                             role="progressbar" 
                                                             style='width: <%# (Convert.ToDouble(Eval("CGPA")) / 4.0) * 100 %>%'>
                                                            <%# Math.Round((Convert.ToDouble(Eval("CGPA")) / 4.0) * 100, 1) %>%
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    
                                    <div class="row mt-4">
                                        <div class="col-md-4">
                                            <div class="stats-card">
                                                <i class="fas fa-star"></i>
                                                <h6>Average CGPA</h6>
                                                <h3><asp:Label ID="lblAvgCGPA" runat="server">0.00</asp:Label></h3>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="stats-card">
                                                <i class="fas fa-arrow-up"></i>
                                                <h6>Highest CGPA</h6>
                                                <h3><asp:Label ID="lblHighestCGPA" runat="server">0.00</asp:Label></h3>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="stats-card">
                                                <i class="fas fa-chart-line"></i>
                                                <h6>Performance</h6>
                                                <h3><asp:Label ID="lblOverallPerformance" runat="server">-</asp:Label></h3>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- PAYMENT TAB CONTENT -->
                       <div class="tab-pane fade" id="payment">
                          <div class="card">
                            <div class="card-header"><h5><i class="fas fa-credit-card"></i> Make a Payment</h5></div>
                            <div class="card-body text-center">
                             <div class="p-5">
                              <i class="fas fa-credit-card fa-5x text-primary mb-4"></i>
                                <h4>Redirecting to Payment Portal...</h4>
                                 <p class="text-muted">You will be redirected to our secure payment gateway.</p>
                                   <asp:Button ID="btnGoToPayment" runat="server" Text="Proceed to Payment" 
                                      CssClass="btn btn-primary btn-lg mt-3" OnClick="btnGoToPayment_Click" />
                               </div>
                             </div>
                           </div>
                         </div>
                        
                        <!-- Notifications Tab -->
                        <div class="tab-pane fade" id="notifications">
                            <div class="card">
                                <div class="card-header"><h5><i class="fas fa-bell"></i> Real-time Notifications</h5></div>
                                <div class="card-body">
                                    <asp:Timer ID="Timer1" runat="server" Interval="30000" OnTick="Timer1_Tick"></asp:Timer>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <asp:Repeater ID="rptNotifications" runat="server">
                                                <ItemTemplate>
                                                    <div class="alert alert-info mb-3">
                                                        <h5><%# Eval("Title") %></h5>
                                                        <p><%# Eval("Message") %></p>
                                                        <small><%# Convert.ToDateTime(Eval("NotificationDate")).ToString("dd/MM/yyyy HH:mm") %></small>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>