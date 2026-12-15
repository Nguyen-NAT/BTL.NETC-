using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace BTL.NETC_;

public partial class Form1 : Form
{
    private const string ConnectionString =
        "Server=AnhNoJoke\\SQLEXPRESS;Database=TEST;Trusted_Connection=true;TrustServerCertificate=True;";

    private SqlConnection? _connection = null;
    private BUS? _bus = null;
    private bool _loadingStudents = false;
    private bool _loadingGrades = false;


    public Form1()
    {
        InitializeComponent();

        // khởi tạo các func cho từng nút 
        connectButton.Click += ConnectButton_Click;
        disconnectButton.Click += DisconnectButton_Click;

        addStudentButton.Click += AddStudent;
        updateStudentButton.Click += UpdateStudent;
        deleteStudentButton.Click += DeleteStudent;
        saveGradeButton.Click += SaveGrade;
        deleteCourseButton.Click += DeleteCourse;
        clearSelectionButton.Click += ClearSelectionAndRefresh;
        courseNameComboBox.SelectedIndexChanged += CourseNameComboBox_SelectedIndexChanged;
        attendanceScoreTextBox.TextChanged += ScoreTextBox_TextChanged;
        midtermScoreTextBox.TextChanged += ScoreTextBox_TextChanged;
        finalScoreTextBox.TextChanged += ScoreTextBox_TextChanged;

        // check mỗi lần chọn sinh viên trong studentsGrid, nếu không đang load crud dữ liệu sinh viên thì load thông tin sinh viên và điểm của sinh viên đó
        studentsGrid.SelectionChanged += StudentsGrid_SelectionChanged;

        // check mỗi lần chọn môn học trong gradesGrid, nếu không đang load crud dữ liệu môn học thì load thông tin môn học và điểm của môn học đó
        gradesGrid.SelectionChanged += GradesGrid_SelectionChanged;

        // mỗi lần thay đổi nội dung trong searchTextBox, nếu đang kết nối SQL Server thì load lại danh sách sinh viên
        searchTextBox.TextChanged += SearchTextBox_TextChanged;

        // khi khởi tạo form, các nút thao tác với cơ sở dữ liệu đều bị vô hiệu hóa cho đến khi kết nối với db
        SetDatabaseControlsEnabled(false);
    }

    #region Xử lý event khi UI thay đổi

    private void DisconnectButton_Click(object? sender, EventArgs e)
    {
        var connection = _connection;
        _connection = null;
        _bus = null;
        connection?.Dispose();

        _loadingStudents = true;
        _loadingGrades = true;
        try
        {
            studentsGrid.DataSource = null;
            studentsGrid.ClearSelection();
            studentsGrid.CurrentCell = null;
            gradesGrid.DataSource = null;
            gradesGrid.ClearSelection();
            gradesGrid.CurrentCell = null;

            classNameComboBox.DataSource = null;
            classNameComboBox.SelectedIndex = -1;
            classNameComboBox.Text = "";
            courseNameComboBox.DataSource = null;
            courseNameComboBox.SelectedIndex = -1;
            courseNameComboBox.Text = "";

            searchTextBox.Clear();
            ClearStudentInputs();
            ClearGradeInputs();
        }
        finally
        {
            _loadingStudents = false;
            _loadingGrades = false;
        }

        SetDatabaseControlsEnabled(false);
        statusLabel.Text = "Đã ngắt kết nối SQL Server";
    }

    private void StudentsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loadingStudents == false)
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
    }

    private void GradesGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loadingGrades == false)
        {
            ShowSelectedGrade();
        }
    }

    private void SearchTextBox_TextChanged(object? sender, EventArgs e)
    {
        if (IsDatabaseConnected())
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
    }

    #endregion


    #region Kết nối SQL Server

    // kết nối SQL Server, nếu kết nối thành công thì tạo các bảng cần thiết và load danh sách sinh viên
    // do đó khi sử dụng ở máy khác các table sẽ được tạo tự động nếu chưa tồn tại
    // Quá tiện lợi, quá dễ dàng, Quality of Life.
    private async void ConnectButton_Click(object? sender, EventArgs e)
    {
        // khi đang kết nối mọi thứ sẽ bị lock hết để đảm bảo db được kết nối hoàn toàn 
        SetDatabaseControlsEnabled(false);
        connectButton.Enabled = false;
        statusLabel.Text = "Đang kết nối SQL Server...";

        try
        {
            _connection = new SqlConnection(ConnectionString);
            await _connection.OpenAsync();
            _bus = new BUS(_connection);
            await _bus.InitializeAsync();

            // lấy danh sách lớp và sinh viên từ db để load vào combobox và datagridview
            LoadClasses();
            LoadCourses();
            LoadStudents();
            statusLabel.Text = "Đã kết nối SQL Server";
        }
        catch (Exception exception)
        {
            if (_connection != null)
            {
                _connection.Dispose();
            }

            _connection = null;
            _bus = null;
            statusLabel.Text = "Kết nối SQL Server thất bại";
            MessageBox.Show(
                exception.Message,
                "Không thể kết nối SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetDatabaseControlsEnabled(IsDatabaseConnected());
        }
    }


    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (_connection != null)
        {
            _connection.Dispose();
        }

        _bus = null;
        base.OnFormClosed(e);
    }

    #endregion

    #region load data lên giao diện

    private void LoadClasses(string? selectedClassName = null)
    {
        classNameComboBox.DataSource = GetBus().LoadClasses();
        classNameComboBox.DisplayMember = "ClassName";
        classNameComboBox.ValueMember = "ClassId";
        classNameComboBox.SelectedIndex = -1;

        if (selectedClassName == null)
        {
            selectedClassName = "";
        }

        classNameComboBox.Text = selectedClassName;
    }

    private void LoadCourses(string? selectedCourseName = null)
    {
        courseNameComboBox.DataSource = GetBus().LoadCourses();
        courseNameComboBox.DisplayMember = "CourseName";
        courseNameComboBox.SelectedIndex = -1;

        if (selectedCourseName == null)
        {
            selectedCourseName = "";
        }

        courseNameComboBox.Text = selectedCourseName;
    }

    private void CourseNameComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (courseNameComboBox.SelectedItem is DataRowView selectedCourse)
        {
            var credits = selectedCourse["CreditCount"];
            courseCreditsTextBox.Text = credits == DBNull.Value
                ? ""
                : Convert.ToString(credits, CultureInfo.CurrentCulture) ?? "";
        }
        else
        {
            courseCreditsTextBox.Clear();
        }
    }

    private void LoadStudents(string? selectedStudentId = null, bool selectFirstRow = true)
    {
        var students = GetBus().LoadStudents(searchTextBox.Text);

        _loadingStudents = true;
        try
        {
            studentsGrid.DataSource = students;
            studentsGrid.ClearSelection();

            DataGridViewRow? selectedRow = null;
            if (string.IsNullOrWhiteSpace(selectedStudentId) == false)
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

            if (selectedRow == null && selectFirstRow && studentsGrid.Rows.Count > 0)
            {
                selectedRow = studentsGrid.Rows[0];
            }

            if (selectedRow != null)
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

     private void LoadGrades(string studentId)
    {
        var grades = GetBus().LoadGrades(studentId);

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

    private void LoadSelectedStudent()
    {
        // Nếu không có hàng nào được chọn hoặc hàng hiện tại là hàng mới, xóa thông tin sinh viên và điểm ở UI
        DataGridViewRow? row = studentsGrid.CurrentRow;
        if (row == null || row.IsNewRow)
        {
            ClearStudentInputs();
            ClearGradeInputs();
            _loadingGrades = true;
            gradesGrid.DataSource = null;
            _loadingGrades = false;
            return;
        }
        // ngược lại lấy thông tin sinh viên từ hàng hiện tại và load điểm của sinh viên đó
        studentIdTextBox.Text = GetCellText(row, "StudentId");
        studentNameTextBox.Text = GetCellText(row, "FullName");
        classNameComboBox.Text = GetCellText(row, "ClassName");
        LoadGrades(studentIdTextBox.Text);
    }

    #endregion

    #region Hiển thị điểm

    private void ShowSelectedGrade()
    {
        if (gradesGrid.SelectedRows.Count == 0)
        {
            ClearGradeInputs();
            return;
        }

        var row = gradesGrid.SelectedRows[0];
        courseNameComboBox.Text = GetCellText(row, "CourseName");
        attendanceScoreTextBox.Text = GetCellText(row, "AttendanceScore");
        midtermScoreTextBox.Text = GetCellText(row, "MidtermScore");
        finalScoreTextBox.Text = GetCellText(row, "FinalScore");
        courseScoreTextBox.Text = GetCellText(row, "CourseScore");
        courseCreditsTextBox.Text = GetCellText(row, "CreditCount");
    }

    private void ScoreTextBox_TextChanged(object? sender, EventArgs e)
    {
        var courseScore = GetBus().CalculateCourseScore(
            attendanceScoreTextBox.Text,
            midtermScoreTextBox.Text,
            finalScoreTextBox.Text);
        if (courseScore.HasValue)
        {
            courseScoreTextBox.Text = courseScore.Value.ToString(
                "0.00",
                CultureInfo.CurrentCulture);
        }
        else
        {
            courseScoreTextBox.Clear();
        }
    }

    #endregion

    #region Thao tác với sinh viên

    private async void AddStudent(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            var studentId = studentIdTextBox.Text.Trim();
            var fullName = studentNameTextBox.Text.Trim();
            var className = classNameComboBox.Text.Trim();
            await GetBus().AddStudentAsync(studentId, fullName, className);

            LoadClasses(className);
            LoadStudents(studentId);
            statusLabel.Text = "Đã thêm sinh viên";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(IsDatabaseConnected());
        }
    }

    private async void UpdateStudent(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            var originalStudentId = GetSelectedStudentId();
            if (originalStudentId == null)
            {
                statusLabel.Text = "Vui lòng chọn sinh viên cần cập nhật";
                return;
            }

            var studentId = studentIdTextBox.Text.Trim();
            var fullName = studentNameTextBox.Text.Trim();
            var className = classNameComboBox.Text.Trim();
            await GetBus().UpdateStudentAsync(
                originalStudentId,
                studentId,
                fullName,
                className);

            LoadClasses(className);
            LoadStudents(studentId);
            statusLabel.Text = "Đã cập nhật sinh viên";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(IsDatabaseConnected());
        }
    }

    private async void DeleteStudent(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            var studentId = GetSelectedStudentId();
            if (studentId == null)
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

            await GetBus().DeleteStudentAsync(studentId);

            LoadStudents();
            statusLabel.Text = "Đã xóa sinh viên";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(IsDatabaseConnected());
        }
    }

    #endregion

    #region Thao tác điểm

    // lưu điểm sinh viên, nếu môn học chưa tồn tại thì thêm môn học mới vào bảng Courses
    private async void SaveGrade(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            // xử lý điểm 1.1 và 1,1 như nhau và thành 1.1, vì vậy thay dấu phẩy bằng dấu chấm trước khi parse
            if (studentsGrid.SelectedRows.Count == 0)
            {
                statusLabel.Text = "Vui lòng chọn sinh viên trước khi thêm môn học";
                return;
            }

            var studentId = GetCellText(studentsGrid.SelectedRows[0], "StudentId");
            if (string.IsNullOrWhiteSpace(studentId))
            {
                statusLabel.Text = "Vui lòng chọn sinh viên trước khi thêm môn học";
                return;
            }

            var courseName = courseNameComboBox.Text.Trim();

            await GetBus().SaveGradeAsync(
                studentId,
                courseName,
                courseCreditsTextBox.Text,
                attendanceScoreTextBox.Text,
                midtermScoreTextBox.Text,
                finalScoreTextBox.Text);

            LoadCourses(courseName);
            LoadStudents(studentId);
            statusLabel.Text = "Đã lưu điểm môn học";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(IsDatabaseConnected());
        }
    }

    private async void DeleteCourse(object? sender, EventArgs e)
    {
        SetDatabaseControlsEnabled(false);
        try
        {
            var studentId = GetSelectedStudentId();
            if (studentId == null)
            {
                statusLabel.Text = "Vui lòng chọn sinh viên và môn học cần xóa";
                return;
            }

            if (gradesGrid.SelectedRows.Count == 0)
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

            await GetBus().DeleteCourseGradeAsync(studentId, courseName);

            LoadCourses();
            LoadStudents(studentId);
            statusLabel.Text = "Đã xóa điểm môn học";
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
        finally
        {
            SetDatabaseControlsEnabled(IsDatabaseConnected());
        }
    }

    #endregion

    #region Hàm hỗ trợ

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
            SetDatabaseControlsEnabled(IsDatabaseConnected());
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

    private BUS GetBus()
    {
        if (_bus != null)
        {
            return _bus;
        }

        throw new InvalidOperationException("Vui lòng kết nối SQL Server trước.");
    }

    private string? GetSelectedStudentId()
    {
        DataGridViewRow? row = studentsGrid.CurrentRow;
        // Nếu không có hàng nào được chọn hoặc hàng hiện tại là hàng mới, trả về null
        if (row == null || row.IsNewRow)
        {
            return null;
        }
        // Trả về giá trị của cột "StudentId" của hàng hiện tại
        return GetCellText(row, "StudentId");
    }

    private string GetCellText(DataGridViewRow row, string columnName)
    {
        string? value = Convert.ToString(
            row.Cells[columnName].Value,
            CultureInfo.CurrentCulture);

        if (value == null)
        {
            return "";
        }

        return value;
    }

    private bool IsDatabaseConnected()
    {
        if (_connection == null)
        {
            return false;
        }

        return _connection.State == ConnectionState.Open;
    }

    private void SetDatabaseControlsEnabled(bool enabled)
    {
        connectButton.Enabled = false;
        if (enabled == false)
        {
            if (_connection == null)
            {
                connectButton.Enabled = true;
            }
        }

        disconnectButton.Enabled = false;
        if (enabled)
        {
            if (IsDatabaseConnected())
            {
                disconnectButton.Enabled = true;
            }
        }

        studentIdTextBox.Enabled = enabled;
        studentNameTextBox.Enabled = enabled;
        classNameComboBox.Enabled = enabled;
        courseNameComboBox.Enabled = enabled;
        courseCreditsTextBox.Enabled = enabled;
        attendanceScoreTextBox.Enabled = enabled;
        midtermScoreTextBox.Enabled = enabled;
        finalScoreTextBox.Enabled = enabled;
        courseScoreTextBox.Enabled = enabled;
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
        classNameComboBox.SelectedIndex = -1;
        classNameComboBox.Text = "";
    }

    private void ClearGradeInputs()
    {
        courseNameComboBox.SelectedIndex = -1;
        courseNameComboBox.Text = "";
        courseCreditsTextBox.Clear();
        attendanceScoreTextBox.Clear();
        midtermScoreTextBox.Clear();
        finalScoreTextBox.Clear();
        courseScoreTextBox.Clear();
    }

    #endregion
}
