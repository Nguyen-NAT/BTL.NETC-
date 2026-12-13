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

        addStudentButton.Click += AddStudent;
        updateStudentButton.Click += UpdateStudent;
        deleteStudentButton.Click += DeleteStudent;
        saveGradeButton.Click += SaveGrade;
        deleteCourseButton.Click += DeleteCourse;
        clearSelectionButton.Click += ClearSelectionAndRefresh;

        // check mỗi lần chọn sinh viên trong studentsGrid, nếu không đang load dữ liệu thì load thông tin sinh viên và điểm của sinh viên đó
        studentsGrid.SelectionChanged += (_, _) =>
        {
            if (!_loadingStudents)
            {
                try
                {
                    LoadSelectedStudent();
                }
                catch (Exception exception)
                {
                    ShowDatabaseError(exception);
                }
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
                try
                {
                    LoadStudents();
                }
                catch (Exception exception)
                {
                    ShowDatabaseError(exception);
                }
            }
        };

        SetDatabaseControlsEnabled(false);
    }

    private async void ConnectButton_Click(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        connectButton.Enabled = false;
        statusLabel.Text = "Đang kết nối SQL Server...";

        try
        {
            _connection = new SqlConnection(ConnectionString);
            await _connection.OpenAsync();
            await CreateTablesAsync();

            LoadStudents();
            statusLabel.Text = "Đã kết nối SQL Server";
        }
        catch (Exception exception)
        {
            _connection?.Dispose();
            _connection = null;
            statusLabel.Text = "Kết nối SQL Server thất bại";
            MessageBox.Show(
                exception.Message,
                "Không thể kết nối SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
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

    private async Task CreateTablesAsync()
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
        await command.ExecuteNonQueryAsync();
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
        // Nếu không có hàng nào được chọn hoặc hàng hiện tại là hàng mới, xóa thông tin sinh viên và điểm
        if (studentsGrid.CurrentRow is not { IsNewRow: false } row)
        {
            ClearStudentInputs();
            ClearGradeInputs();
            _loadingGrades = true;
            gradesGrid.DataSource = null;
            _loadingGrades = false;
            return;
        }
        // ngược lại lấy thông tin sinh viên từ hàng hiện tại và load điểm của sinh viên đó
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

    private async void AddStudent(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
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
            await command.ExecuteNonQueryAsync();

            LoadStudents(studentId);
            statusLabel.Text = "Đã thêm sinh viên";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
        }
    }

    private async void UpdateStudent(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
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
            await command.ExecuteNonQueryAsync();

            LoadStudents(studentId);
            statusLabel.Text = "Đã cập nhật sinh viên";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
        }
    }

    private async void DeleteStudent(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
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
            await command.ExecuteNonQueryAsync();

            LoadStudents();
            statusLabel.Text = "Đã xóa sinh viên";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
        }
    }
    // lưu điểm sinh viên, nếu môn học chưa tồn tại thì thêm môn học mới vào bảng Courses
    private async void SaveGrade(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            // xử lý điểm 1.1 và 1,1 như nhau và thành 1.1, vì vậy thay dấu phẩy bằng dấu chấm trước khi parse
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
            await command.ExecuteNonQueryAsync();

            LoadStudents(studentId);
            statusLabel.Text = "Đã lưu điểm môn học";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
        }
    }

    private async void DeleteCourse(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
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
            await command.ExecuteNonQueryAsync();

            LoadStudents(studentId);
            statusLabel.Text = "Đã xóa điểm môn học";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
        }
    }

    private void ClearSelectionAndRefresh(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            searchTextBox.Clear();
            studentsGrid.ClearSelection();
            studentsGrid.CurrentCell = null;
            ClearStudentInputs();
            ClearGradeInputs();
            LoadStudents(selectFirstRow: false);
            statusLabel.Text = "Đã làm mới dữ liệu";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(_connection is { State: ConnectionState.Open });
        }
    }

    private void ShowDatabaseError(Exception exception)
    {
        statusLabel.Text = "Thao tác với dữ liệu thất bại";
        MessageBox.Show(
            exception.Message,
            "Lỗi dữ liệu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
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
        // lấy dữ liệu từ các TextBox và loại bỏ khoảng trắng ở đầu và cuối
        studentId = studentIdTextBox.Text.Trim();
        fullName = studentNameTextBox.Text.Trim();
        className = classNameTextBox.Text.Trim();
            // nếu bỏ trống bất kỳ
        if (studentId.Length == 0 || fullName.Length == 0 || className.Length == 0)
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
        // Nếu không có hàng nào được chọn hoặc hàng hiện tại là hàng mới, trả về null
        if (row is null || row.IsNewRow)
        {
            return null;
        }
        // Trả về giá trị của cột "StudentId" của hàng hiện tại
        return Convert.ToString(row.Cells["StudentId"].Value);
    }

    private void SetDatabaseControlsEnabled(bool enabled)
    {
        connectButton.Enabled = !enabled && _connection is null;
        disconnectButton.Enabled = enabled && _connection is { State: ConnectionState.Open };
        studentIdTextBox.Enabled = enabled;
        studentNameTextBox.Enabled = enabled;
        classNameTextBox.Enabled = enabled;
        courseNameTextBox.Enabled = enabled;
        scoreTextBox.Enabled = enabled;
        addStudentButton.Enabled = enabled;
        updateStudentButton.Enabled = enabled;
        deleteStudentButton.Enabled = enabled;
        saveGradeButton.Enabled = enabled;
        deleteCourseButton.Enabled = enabled;
        searchTextBox.Enabled = enabled;
        clearSelectionButton.Enabled = enabled;
        studentsGrid.Enabled = enabled;
        gradesGrid.Enabled = enabled;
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
