namespace BTL.NETC_;

partial class Form1
{
    // for connecting database
    private Button connectButton = new();
    private Button disconnectButton = new();

    private TextBox studentIdTextBox = new();
    private TextBox studentNameTextBox = new();
    private ComboBox classNameComboBox = new();
    private ComboBox courseNameComboBox = new();
    private TextBox attendanceScoreTextBox = new();
    private TextBox midtermScoreTextBox = new();
    private TextBox finalScoreTextBox = new();
    private TextBox courseScoreTextBox = new();
    private TextBox searchTextBox = new();

    
    private Label statusLabel = new();


    private DataGridView studentsGrid = new();
    private DataGridView gradesGrid = new();


    private Button addStudentButton = new();
    private Button updateStudentButton = new();
    private Button deleteStudentButton = new();
    private Button saveGradeButton = new();
    private Button deleteCourseButton = new();
    private Button clearSelectionButton = new();

    //chia danh sách sinh viên và bảng điểm
    private SplitContainer dataSplitContainer = new();

    private void InitializeComponent()
    {
        var connectionButtonPanel = new FlowLayoutPanel();

        SuspendLayout();

        //nhóm nút kết nối đến db
        connectButton.AutoSize = true;
        connectButton.Text = "Kết nối";

        disconnectButton.AutoSize = true;
        disconnectButton.Enabled = false;
        disconnectButton.Text = "Ngắt kết nối";

        connectionButtonPanel.AutoSize = true;
        connectionButtonPanel.Controls.Add(connectButton);
        connectionButtonPanel.Controls.Add(disconnectButton);
        connectionButtonPanel.Dock = DockStyle.Fill;
        connectionButtonPanel.FlowDirection = FlowDirection.LeftToRight;
        connectionButtonPanel.Padding = new Padding(0);
        connectionButtonPanel.WrapContents = false;
        connectButton.Margin = new Padding(2, 0, 2, 0);
        disconnectButton.Margin = new Padding(2, 0, 2, 0);

        // Component: cửa sổ chính
        AutoScaleMode = AutoScaleMode.Font;

        Text = "Quản lý điểm sinh viên";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 720);
        Size = new Size(1250, 820);
        Font = new Font("Segoe UI", 9F);

        // Component: bố cục chính
        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 4,
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 205));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(mainLayout);

        // Component: tiêu đề và mô tả
        var headerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
        };
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        headerLayout.Controls.Add(new Label
        {
            Text = "QUẢN LÝ ĐIỂM SINH VIÊN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 78, 121),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        headerLayout.Controls.Add(new Label
        {
            Text = "Học bổng đề xuất: điểm trung bình từ 8,5 trở lên và không có môn dưới 5,0.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(80, 80, 80),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 1);
        mainLayout.Controls.Add(headerLayout, 0, 0);

        // Component: thanh kéo điều chỉnh độ rộng hai khu vực nhập liệu
        var inputSplitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(1200, 168),
            SplitterDistance = 660,
            Panel1MinSize = 380,
            Panel2MinSize = 300,
            Padding = new Padding(0, 4, 0, 8),
        };
        mainLayout.Controls.Add(inputSplitContainer, 0, 1);

        // Component: thông tin sinh viên và các nút thao tác
        var studentGroupBox = new GroupBox
        {
            Text = "Thông tin sinh viên",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
        };
        var studentFieldsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(4),
        };
        studentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        studentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        studentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        studentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        studentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        studentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        studentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        AddLabeledInput(studentFieldsLayout, "Mã SV:", studentIdTextBox, 0, 0);
        AddLabeledInput(studentFieldsLayout, "Họ tên:", studentNameTextBox, 2, 0);
        classNameComboBox.DropDownStyle = ComboBoxStyle.DropDown;
        AddLabeledInput(studentFieldsLayout, "Lớp:", classNameComboBox, 0, 1);

        var studentActionsPanel = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
        };
        ConfigureButton(addStudentButton, "Thêm sinh viên");
        ConfigureButton(updateStudentButton, "Cập nhật");
        ConfigureButton(deleteStudentButton, "Xóa sinh viên");
        studentActionsPanel.Controls.AddRange(
            [addStudentButton, updateStudentButton, deleteStudentButton]);
        studentFieldsLayout.Controls.Add(studentActionsPanel, 0, 2);
        studentFieldsLayout.SetColumnSpan(studentActionsPanel, 4);
        studentGroupBox.Controls.Add(studentFieldsLayout);
        inputSplitContainer.Panel1.Controls.Add(studentGroupBox);

        // Component: nhập môn học, điểm và các nút thao tác
        var courseGroupBox = new GroupBox
        {
            Text = "Môn học và điểm",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
        };
        var gradeFieldsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(4),
        };
        gradeFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        gradeFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        gradeFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));
        gradeFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        gradeFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        gradeFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        gradeFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        gradeFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        courseNameComboBox.DropDownStyle = ComboBoxStyle.DropDown;
        AddLabeledInput(gradeFieldsLayout, "Môn học:", courseNameComboBox, 0, 0);
        AddLabeledInput(gradeFieldsLayout, "CC (10%):", attendanceScoreTextBox, 2, 0);
        AddLabeledInput(gradeFieldsLayout, "GK (30%):", midtermScoreTextBox, 0, 1);
        AddLabeledInput(gradeFieldsLayout, "CK (60%):", finalScoreTextBox, 2, 1);
        AddLabeledInput(gradeFieldsLayout, "Điểm HP:", courseScoreTextBox, 0, 2);
        courseScoreTextBox.ReadOnly = true;
        courseScoreTextBox.TabStop = false;

        var gradeActionsPanel = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
        };
        ConfigureButton(saveGradeButton, "Thêm / cập nhật điểm");
        ConfigureButton(deleteCourseButton, "Xóa môn");
        gradeActionsPanel.Controls.AddRange([saveGradeButton, deleteCourseButton]);
        gradeFieldsLayout.Controls.Add(gradeActionsPanel, 0, 3);
        gradeFieldsLayout.SetColumnSpan(gradeActionsPanel, 4);
        courseGroupBox.Controls.Add(gradeFieldsLayout);
        inputSplitContainer.Panel2.Controls.Add(courseGroupBox);

        // Component: tra cứu, sắp xếp và kết nối
        var searchLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            Padding = new Padding(0, 4, 0, 8),
        };
        searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65));
        searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        searchLayout.Controls.Add(new Label
        {
            Text = "Tra cứu:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.PlaceholderText = "Mã SV, họ tên, lớp hoặc môn học...";
        searchLayout.Controls.Add(searchTextBox, 1, 0);
        searchLayout.Controls.Add(connectionButtonPanel, 2, 0);
        clearSelectionButton.Text = "Bỏ chọn / làm mới";
        clearSelectionButton.Dock = DockStyle.Fill;
        clearSelectionButton.Margin = new Padding(8, 0, 0, 0);
        searchLayout.Controls.Add(clearSelectionButton, 3, 0);
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.AutoEllipsis = true;
        statusLabel.TextAlign = ContentAlignment.MiddleRight;
        statusLabel.ForeColor = Color.FromArgb(80, 80, 80);
        statusLabel.Margin = new Padding(6, 0, 2, 0);
        searchLayout.Controls.Add(statusLabel, 4, 0);
        mainLayout.Controls.Add(searchLayout, 0, 2);

        // Component: bảng sinh viên bên trái và bảng điểm bên phải
        dataSplitContainer.Dock = DockStyle.Fill;
        dataSplitContainer.Orientation = Orientation.Vertical;
        dataSplitContainer.Size = new Size(1600, 600);
        dataSplitContainer.SplitterDistance = 700;

        ConfigureGrid(studentsGrid);
        ConfigureGrid(gradesGrid);
        studentsGrid.AutoGenerateColumns = false;
        gradesGrid.AutoGenerateColumns = false;

        studentsGrid.Columns.Add("StudentId", "Mã SV");
        studentsGrid.Columns["StudentId"]!.DataPropertyName = "StudentId";
        studentsGrid.Columns.Add("FullName", "Họ tên");
        studentsGrid.Columns["FullName"]!.DataPropertyName = "FullName";
        studentsGrid.Columns.Add("ClassName", "Lớp");
        studentsGrid.Columns["ClassName"]!.DataPropertyName = "ClassName";
        studentsGrid.Columns.Add("CourseCount", "Số môn");
        studentsGrid.Columns["CourseCount"]!.DataPropertyName = "CourseCount";
        studentsGrid.Columns.Add("AverageScore", "Điểm trung bình");
        studentsGrid.Columns["AverageScore"]!.DataPropertyName = "AverageScore";
        studentsGrid.Columns.Add("Rank", "Xếp hạng");
        studentsGrid.Columns["Rank"]!.DataPropertyName = "Rank";
        studentsGrid.Columns.Add("Scholarship", "Học bổng");
        studentsGrid.Columns["Scholarship"]!.DataPropertyName = "Scholarship";
        studentsGrid.Columns["StudentId"]!.FillWeight = 60;
        studentsGrid.Columns["FullName"]!.FillWeight = 120;
        studentsGrid.Columns["ClassName"]!.FillWeight = 60;
        studentsGrid.Columns["CourseCount"]!.FillWeight = 50;
        studentsGrid.Columns["AverageScore"]!.FillWeight = 80;
        studentsGrid.Columns["Rank"]!.FillWeight = 55;
        studentsGrid.Columns["Scholarship"]!.FillWeight = 80;

        // Component: các cột của bảng điểm
        gradesGrid.Columns.Add("CourseName", "Môn học");
        gradesGrid.Columns["CourseName"]!.DataPropertyName = "CourseName";
        gradesGrid.Columns.Add("AttendanceScore", "Chuyên cần");
        gradesGrid.Columns["AttendanceScore"]!.DataPropertyName = "AttendanceScore";
        gradesGrid.Columns.Add("MidtermScore", "Giữa kỳ");
        gradesGrid.Columns["MidtermScore"]!.DataPropertyName = "MidtermScore";
        gradesGrid.Columns.Add("FinalScore", "Cuối kỳ");
        gradesGrid.Columns["FinalScore"]!.DataPropertyName = "FinalScore";
        gradesGrid.Columns.Add("CourseScore", "Điểm học phần");
        gradesGrid.Columns["CourseScore"]!.DataPropertyName = "CourseScore";
        gradesGrid.Columns["CourseName"]!.FillWeight = 75;
        gradesGrid.Columns["AttendanceScore"]!.FillWeight = 55;
        gradesGrid.Columns["MidtermScore"]!.FillWeight = 55;
        gradesGrid.Columns["FinalScore"]!.FillWeight = 55;
        gradesGrid.Columns["CourseScore"]!.FillWeight = 65;

        // Component: tiêu đề và nội dung của hai bảng
        var studentsSection = CreateGridSection(
            "Danh sách sinh viên",
            studentsGrid);

        var gradesSection = CreateGridSection(
            "Bảng điểm môn học của sinh viên đang chọn",
            gradesGrid);

        dataSplitContainer.Panel1.Controls.Add(studentsSection);
        dataSplitContainer.Panel2.Controls.Add(gradesSection);
        mainLayout.Controls.Add(dataSplitContainer, 0, 3);

        ResumeLayout(false);
    }

    // Tạo một nhãn và ô nhập liệu trong bố cục dạng bảng.
    private static void AddLabeledInput(
        TableLayoutPanel layout,
        string labelText,
        Control input,
        int labelColumn,
        int row)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };
        input.Dock = DockStyle.Fill;
        layout.Controls.Add(label, labelColumn, row);
        layout.Controls.Add(input, labelColumn + 1, row);
    }

    // Cấu hình giao diện chung cho nút.
    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.AutoSize = true;
        button.MinimumSize = new Size(92, 32);
        button.Margin = new Padding(3, 5, 6, 3);
    }

    // Cấu hình chung cho bảng dữ liệu.
    private static void ConfigureGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.Fixed3D;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    }

    // Tạo component gồm tiêu đề và bảng dữ liệu.
    private static Control CreateGridSection(string title, DataGridView grid)
    {
        var sectionLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 4, 0, 4),
        };
        sectionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        sectionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sectionLayout.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        sectionLayout.Controls.Add(grid, 0, 1);
        return sectionLayout;
    }
}
