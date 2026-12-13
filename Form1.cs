using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace BTL.NETC_;

public partial class Form1 : Form
{
    private const string ConnectionString =
        "Server=DESKTOP-PNS337E\\SQLEXPRESS;Database=TEST;Trusted_Connection=true;TrustServerCertificate=True;";

    private SqlConnection? _connection;
    private bool _loadingStudents;
    private bool _loadingGrades;

    public Form1()
    {
        InitializeComponent();
        // Attach event handlers to buttons and controls
        connectButton.Click += ConnectButton_Click;
        disconnectButton.Click += (_, _) => Disconnect();
        addStudentButton.Click += (_, _) => RunDatabaseAction(AddStudent, "Không thể thêm sinh viên");
        updateStudentButton.Click += (_, _) => RunDatabaseAction(UpdateStudent, "Không thể cập nhật sinh viên");
        deleteStudentButton.Click += (_, _) => RunDatabaseAction(DeleteStudent, "Không thể xóa sinh viên");
        saveGradeButton.Click += (_, _) => RunDatabaseAction(SaveGrade, "Không thể lưu điểm");
        deleteCourseButton.Click += (_, _) => RunDatabaseAction(DeleteCourse, "Không thể xóa điểm môn học");
        clearSelectionButton.Click += (_, _) => RunDatabaseAction(ClearSelectionAndRefresh, "Không thể làm mới dữ liệu");
        // Handle the SelectionChanged event for studentsGrid and gradesGrid
        studentsGrid.SelectionChanged += (_, _) =>
        {
            if (!_loadingStudents)
            {
                RunDatabaseAction(LoadSelectedStudent, "Không thể tải bảng điểm");
            }
        };
        gradesGrid.SelectionChanged += (_, _) =>
        {
            if (!_loadingGrades)
            {
                ShowSelectedGrade();
            }
        };
        searchTextBox.TextChanged += (_, _) =>
        {
            if (_connection is { State: ConnectionState.Open })
            {
                RunDatabaseAction(() => LoadStudents(), "Không thể tìm kiếm sinh viên");
            }
        };

        SetDatabaseControlsEnabled(false);
    }

    private void ConnectButton_Click(object? sender, EventArgs e)
    {
        connectButton.Enabled = false;
        statusLabel.Text = "Đang kết nối SQL Server...";

        try
        {
            _connection = new SqlConnection(ConnectionString);
            _connection.Open();
            CreateTables();

            disconnectButton.Enabled = true;
            SetDatabaseControlsEnabled(true);
            statusLabel.Text = "Đã kết nối SQL Server";
            LoadStudents();
        }
        catch (Exception exception) when (
            exception is SqlException or ArgumentException or InvalidOperationException)
        {
            _connection?.Dispose();
            _connection = null;
            connectButton.Enabled = true;
            statusLabel.Text = "Kết nối SQL Server thất bại";
            MessageBox.Show(
                exception.Message,
                "Không thể kết nối SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void Disconnect()
    {
        _connection?.Dispose();
        _connection = null;
        connectButton.Enabled = true;
        disconnectButton.Enabled = false;
        SetDatabaseControlsEnabled(false);
        studentsGrid.DataSource = null;
        gradesGrid.DataSource = null;
        ClearStudentInputs();
        ClearGradeInputs();
        statusLabel.Text = "Đã ngắt kết nối SQL Server";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _connection?.Dispose();
        base.OnFormClosed(e);
    }

    private void CreateTables()
    {
        const string query = """
            IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Students
                (
                    StudentId NVARCHAR(50) NOT NULL PRIMARY KEY,
                    FullName NVARCHAR(150) NOT NULL,
                    ClassName NVARCHAR(100) NOT NULL
                );
            END;

            IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Courses
                (
                    CourseId INT IDENTITY(1,1) PRIMARY KEY,
                    CourseName NVARCHAR(150) NOT NULL UNIQUE
                );
            END;

            IF OBJECT_ID(N'dbo.Grades', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Grades
                (
                    StudentId NVARCHAR(50) NOT NULL,
                    CourseId INT NOT NULL,
                    Score DECIMAL(4,2) NOT NULL CHECK (Score >= 0 AND Score <= 10),
                    PRIMARY KEY (StudentId, CourseId),
                    FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId)
                        ON UPDATE CASCADE ON DELETE CASCADE,
                    FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId)
                        ON DELETE CASCADE
                );
            END;
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        command.ExecuteNonQuery();
    }

    private void LoadStudents(string? selectedStudentId = null, bool selectFirstRow = true)
    {
        const string query = """
            SELECT
                s.StudentId,
                s.FullName,
                s.ClassName,
                COUNT(g.CourseId) AS CourseCount,
                CAST(AVG(g.Score) AS DECIMAL(4,2)) AS AverageScore,
                CAST(N'' AS NVARCHAR(30)) AS [Rank],
                CASE
                    WHEN COUNT(g.CourseId) > 0
                        AND AVG(g.Score) >= 8.5
                        AND MIN(g.Score) >= 5.0
                    THEN N'Đề xuất'
                    ELSE N'Không đề xuất'
                END AS Scholarship
            FROM dbo.Students AS s
            LEFT JOIN dbo.Grades AS g ON g.StudentId = s.StudentId
            WHERE @SearchPattern = N'%%'
                OR s.StudentId LIKE @SearchPattern
                OR s.FullName LIKE @SearchPattern
                OR s.ClassName LIKE @SearchPattern
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.Grades AS sg
                    INNER JOIN dbo.Courses AS c ON c.CourseId = sg.CourseId
                    WHERE sg.StudentId = s.StudentId
                        AND c.CourseName LIKE @SearchPattern
                )
            GROUP BY s.StudentId, s.FullName, s.ClassName
            ORDER BY
                CASE WHEN COUNT(g.CourseId) = 0 THEN 1 ELSE 0 END,
                AVG(g.Score) DESC;
            """;

        var students = new DataTable();
        using var adapter = new SqlDataAdapter(query, GetOpenConnection());
        adapter.SelectCommand!.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 4000).Value =
            $"%{searchTextBox.Text.Trim()}%";
        adapter.Fill(students);

        _loadingStudents = true;
        try
        {
            studentsGrid.DataSource = students;
            studentsGrid.ClearSelection();

            DataGridViewRow? selectedRow = null;
            if (!string.IsNullOrWhiteSpace(selectedStudentId))
            {
                foreach (DataGridViewRow row in studentsGrid.Rows)
                {
                    if (Convert.ToString(row.Cells["StudentId"].Value) == selectedStudentId)
                    {
                        selectedRow = row;
                        break;
                    }
                }
            }

            if (selectedRow is null && selectFirstRow && studentsGrid.Rows.Count > 0)
            {
                selectedRow = studentsGrid.Rows[0];
            }

            if (selectedRow is not null)
            {
                selectedRow.Selected = true;
                studentsGrid.CurrentCell = selectedRow.Cells["StudentId"];
            }
            else
            {
                studentsGrid.CurrentCell = null;
            }
        }
        finally
        {
            _loadingStudents = false;
        }

        LoadSelectedStudent();
    }

    private void LoadSelectedStudent()
    {
        if (studentsGrid.CurrentRow is not { IsNewRow: false } row)
        {
            ClearStudentInputs();
            ClearGradeInputs();
            _loadingGrades = true;
            gradesGrid.DataSource = null;
            _loadingGrades = false;
            return;
        }

        studentIdTextBox.Text = Convert.ToString(row.Cells["StudentId"].Value) ?? "";
        studentNameTextBox.Text = Convert.ToString(row.Cells["FullName"].Value) ?? "";
        classNameTextBox.Text = Convert.ToString(row.Cells["ClassName"].Value) ?? "";
        LoadGrades(studentIdTextBox.Text);
    }

    private void LoadGrades(string studentId)
    {
        const string query = """
            SELECT c.CourseName, g.Score
            FROM dbo.Grades AS g
            INNER JOIN dbo.Courses AS c ON c.CourseId = g.CourseId
            WHERE g.StudentId = @StudentId
            ORDER BY c.CourseName;
            """;

        var grades = new DataTable();
        using var adapter = new SqlDataAdapter(query, GetOpenConnection());
        adapter.SelectCommand!.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value =
            studentId;
        adapter.Fill(grades);

        _loadingGrades = true;
        try
        {
            gradesGrid.DataSource = grades;
            gradesGrid.ClearSelection();
            gradesGrid.CurrentCell = null;
        }
        finally
        {
            _loadingGrades = false;
        }

        ClearGradeInputs();
    }

    private void ShowSelectedGrade()
    {
        if (gradesGrid.SelectedRows.Count == 0)
        {
            ClearGradeInputs();
            return;
        }

        var row = gradesGrid.SelectedRows[0];
        courseNameTextBox.Text = Convert.ToString(row.Cells["CourseName"].Value) ?? "";
        scoreTextBox.Text = Convert.ToString(
            row.Cells["Score"].Value,
            CultureInfo.CurrentCulture) ?? "";
    }

    private void AddStudent()
    {
        if (!ReadStudentInputs(out var studentId, out var fullName, out var className))
        {
            return;
        }

        const string query = """
            INSERT INTO dbo.Students (StudentId, FullName, ClassName)
            VALUES (@StudentId, @FullName, @ClassName);
            """;
        using var command = new SqlCommand(query, GetOpenConnection());
        AddStudentParameters(command, studentId, fullName, className);
        command.ExecuteNonQuery();

        LoadStudents(studentId);
        statusLabel.Text = "Đã thêm sinh viên";
    }

    private void UpdateStudent()
    {
        var originalStudentId = GetSelectedStudentId();
        if (originalStudentId is null)
        {
            statusLabel.Text = "Vui lòng chọn sinh viên cần cập nhật";
            return;
        }

        if (!ReadStudentInputs(out var studentId, out var fullName, out var className))
        {
            return;
        }

        const string query = """
            UPDATE dbo.Students
            SET StudentId = @StudentId, FullName = @FullName, ClassName = @ClassName
            WHERE StudentId = @OriginalStudentId;
            """;
        using var command = new SqlCommand(query, GetOpenConnection());
        AddStudentParameters(command, studentId, fullName, className);
        command.Parameters.Add("@OriginalStudentId", SqlDbType.NVarChar, 50).Value =
            originalStudentId;
        command.ExecuteNonQuery();

        LoadStudents(studentId);
        statusLabel.Text = "Đã cập nhật sinh viên";
    }

    private void DeleteStudent()
    {
        var studentId = GetSelectedStudentId();
        if (studentId is null)
        {
            statusLabel.Text = "Vui lòng chọn sinh viên cần xóa";
            return;
        }

        if (MessageBox.Show(
            $"Xóa sinh viên {studentId} và toàn bộ điểm của sinh viên này?",
            "Xác nhận xóa sinh viên",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        using var command = new SqlCommand(
            "DELETE FROM dbo.Students WHERE StudentId = @StudentId;",
            GetOpenConnection());
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        command.ExecuteNonQuery();

        LoadStudents();
        statusLabel.Text = "Đã xóa sinh viên";
    }

    private void SaveGrade()
    {
        var studentId = GetSelectedStudentId();
        var courseName = courseNameTextBox.Text.Trim();
        var scoreText = scoreTextBox.Text.Trim().Replace(',', '.');

        if (studentId is null)
        {
            statusLabel.Text = "Vui lòng chọn sinh viên trước khi lưu điểm";
            return;
        }

        if (courseName.Length == 0 || courseName.Length > 150)
        {
            statusLabel.Text = "Tên môn học không hợp lệ";
            return;
        }

        if (!decimal.TryParse(
                scoreText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var score)
            || score is < 0 or > 10)
        {
            statusLabel.Text = "Điểm phải là số từ 0 đến 10";
            return;
        }

        const string query = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Courses WHERE CourseName = @CourseName)
                INSERT INTO dbo.Courses (CourseName) VALUES (@CourseName);

            DECLARE @CourseId INT;
            SELECT @CourseId = CourseId
            FROM dbo.Courses
            WHERE CourseName = @CourseName;

            IF EXISTS
            (
                SELECT 1 FROM dbo.Grades
                WHERE StudentId = @StudentId AND CourseId = @CourseId
            )
                UPDATE dbo.Grades
                SET Score = @Score
                WHERE StudentId = @StudentId AND CourseId = @CourseId;
            ELSE
                INSERT INTO dbo.Grades (StudentId, CourseId, Score)
                VALUES (@StudentId, @CourseId, @Score);
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 150).Value = courseName;
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        var scoreParameter = command.Parameters.Add("@Score", SqlDbType.Decimal);
        scoreParameter.Precision = 4;
        scoreParameter.Scale = 2;
        scoreParameter.Value = score;
        command.ExecuteNonQuery();

        LoadStudents(studentId);
        statusLabel.Text = "Đã lưu điểm môn học";
    }

    private void DeleteCourse()
    {
        var studentId = GetSelectedStudentId();
        if (studentId is null || gradesGrid.SelectedRows.Count == 0)
        {
            statusLabel.Text = "Vui lòng chọn sinh viên và môn học cần xóa";
            return;
        }

        var courseName = Convert.ToString(
            gradesGrid.SelectedRows[0].Cells["CourseName"].Value);
        if (string.IsNullOrWhiteSpace(courseName))
        {
            statusLabel.Text = "Không xác định được môn học";
            return;
        }

        if (MessageBox.Show(
            $"Xóa điểm môn {courseName} của sinh viên {studentId}?",
            "Xác nhận xóa điểm môn học",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        const string query = """
            DELETE g
            FROM dbo.Grades AS g
            INNER JOIN dbo.Courses AS c ON c.CourseId = g.CourseId
            WHERE g.StudentId = @StudentId AND c.CourseName = @CourseName;

            DELETE c
            FROM dbo.Courses AS c
            WHERE c.CourseName = @CourseName
                AND NOT EXISTS
                (
                    SELECT 1 FROM dbo.Grades WHERE CourseId = c.CourseId
                );
            """;
        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 150).Value = courseName;
        command.ExecuteNonQuery();

        LoadStudents(studentId);
        statusLabel.Text = "Đã xóa điểm môn học";
    }

    private void ClearSelectionAndRefresh()
    {
        searchTextBox.Clear();
        studentsGrid.ClearSelection();
        studentsGrid.CurrentCell = null;
        ClearStudentInputs();
        ClearGradeInputs();
        LoadStudents(selectFirstRow: false);
        statusLabel.Text = "Đã làm mới dữ liệu";
    }

    private void RunDatabaseAction(Action action, string errorMessage)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (
            exception is SqlException or InvalidOperationException or ArgumentException)
        {
            statusLabel.Text = errorMessage;
            MessageBox.Show(
                exception.Message,
                errorMessage,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private SqlConnection GetOpenConnection()
    {
        if (_connection is { State: ConnectionState.Open } connection)
        {
            return connection;
        }

        throw new InvalidOperationException("Vui lòng kết nối SQL Server trước.");
    }

    private bool ReadStudentInputs(
        out string studentId,
        out string fullName,
        out string className)
    {
        studentId = studentIdTextBox.Text.Trim();
        fullName = studentNameTextBox.Text.Trim();
        className = classNameTextBox.Text.Trim();

        if (studentId.Length == 0 || studentId.Length > 50
            || fullName.Length == 0 || fullName.Length > 150
            || className.Length == 0 || className.Length > 100)
        {
            statusLabel.Text = "Mã SV, họ tên và lớp là bắt buộc";
            return false;
        }

        return true;
    }

    private static void AddStudentParameters(
        SqlCommand command,
        string studentId,
        string fullName,
        string className)
    {
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = fullName;
        command.Parameters.Add("@ClassName", SqlDbType.NVarChar, 100).Value = className;
    }

    private string? GetSelectedStudentId()
    {
        var row = studentsGrid.CurrentRow;
        if (row is null || row.IsNewRow)
        {
            return null;
        }

        return Convert.ToString(row.Cells["StudentId"].Value);
    }

    private void SetDatabaseControlsEnabled(bool enabled)
    {
        addStudentButton.Enabled = enabled;
        updateStudentButton.Enabled = enabled;
        deleteStudentButton.Enabled = enabled;
        saveGradeButton.Enabled = enabled;
        deleteCourseButton.Enabled = enabled;
        searchTextBox.Enabled = enabled;
        clearSelectionButton.Enabled = enabled;
    }

    private void ClearStudentInputs()
    {
        studentIdTextBox.Clear();
        studentNameTextBox.Clear();
        classNameTextBox.Clear();
    }

    private void ClearGradeInputs()
    {
        courseNameTextBox.Clear();
        scoreTextBox.Clear();
    }
}
