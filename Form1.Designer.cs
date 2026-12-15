namespace BTL.NETC_;

partial class Form1
{
    private Button connectButton = new();
    private Button disconnectButton = new();

    private TextBox studentIdTextBox = new();
    private TextBox studentNameTextBox = new();
    private ComboBox classNameComboBox = new();
    private ComboBox courseNameComboBox = new();
    private TextBox attendanceScoreTextBox = new();
    private TextBox midtermScoreTextBox = new();
    private TextBox finalScoreTextBox = new();
    private TextBox courseCreditsTextBox = new();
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

    private SplitContainer dataSplitContainer = new();

    private void InitializeComponent()
    {
        SuspendLayout();
        InitializeWindow();
        Controls.Add(CreateMainLayout(CreateConnectionPanel()));
        ResumeLayout(false);
    }

    private void InitializeWindow()
    {
        AutoScaleMode = AutoScaleMode.Font;
        Text = "Quản lý điểm sinh viên";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 720);
        Size = new Size(1250, 820);
        Font = new Font("Segoe UI", 9F);
    }

    private FlowLayoutPanel CreateConnectionPanel()
    {
        connectButton.AutoSize = true;
        connectButton.Text = "Kết nối";
        connectButton.Margin = new Padding(2, 0, 2, 0);

        disconnectButton.AutoSize = true;
        disconnectButton.Enabled = false;
        disconnectButton.Text = "Ngắt kết nối";
        disconnectButton.Margin = new Padding(2, 0, 2, 0);

        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0),
            WrapContents = false,
        };
        panel.Controls.Add(connectButton);
        panel.Controls.Add(disconnectButton);
        return panel;
    }

    private TableLayoutPanel CreateMainLayout(FlowLayoutPanel connectionPanel)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 4,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 205));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(CreateHeader(), 0, 0);
        layout.Controls.Add(CreateInputAreas(), 0, 1);
        layout.Controls.Add(CreateSearchLayout(connectionPanel), 0, 2);
        layout.Controls.Add(CreateDataLayout(), 0, 3);
        return layout;
    }

    private static Control CreateHeader()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        layout.Controls.Add(new Label
        {
            Text = "QUẢN LÝ ĐIỂM SINH VIÊN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 78, 121),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "GPA hệ 4.0 có trọng số tín chỉ; cần nhập đủ tín chỉ. Học bổng vẫn xét điểm hệ 10.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(80, 80, 80),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 1);
        return layout;
    }

    private SplitContainer CreateInputAreas()
    {
        var container = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            Size = new Size(1200, 168),
            SplitterDistance = 660,
            Panel1MinSize = 380,
            Panel2MinSize = 300,
            Padding = new Padding(0, 4, 0, 8),
        };
        container.Panel1.Controls.Add(CreateStudentInputGroup());
        container.Panel2.Controls.Add(CreateCourseInputGroup());
        return container;
    }

    private Control CreateStudentInputGroup()
    {
        var group = new GroupBox
        {
            Text = "Thông tin sinh viên",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
        };
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(4),
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        AddLabeledInput(fields, "Mã SV:", studentIdTextBox, 0, 0);
        AddLabeledInput(fields, "Họ tên:", studentNameTextBox, 2, 0);
        classNameComboBox.DropDownStyle = ComboBoxStyle.DropDown;
        AddLabeledInput(fields, "Lớp:", classNameComboBox, 0, 1);

        var actions = new FlowLayoutPanel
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
        actions.Controls.AddRange([addStudentButton, updateStudentButton, deleteStudentButton]);
        fields.Controls.Add(actions, 0, 2);
        fields.SetColumnSpan(actions, 4);
        group.Controls.Add(fields);
        return group;
    }

    private Control CreateCourseInputGroup()
    {
        var group = new GroupBox
        {
            Text = "Môn học và điểm",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
        };
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(4),
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        courseNameComboBox.DropDownStyle = ComboBoxStyle.DropDown;
        AddLabeledInput(fields, "Môn học:", courseNameComboBox, 0, 0);
        AddLabeledInput(fields, "CC (10%):", attendanceScoreTextBox, 2, 0);
        AddLabeledInput(fields, "GK (30%):", midtermScoreTextBox, 0, 1);
        AddLabeledInput(fields, "CK (60%):", finalScoreTextBox, 2, 1);
        AddLabeledInput(fields, "Điểm HP:", courseScoreTextBox, 0, 2);
        AddLabeledInput(fields, "Tín chỉ:", courseCreditsTextBox, 2, 2);
        courseScoreTextBox.ReadOnly = true;
        courseScoreTextBox.TabStop = false;

        var actions = new FlowLayoutPanel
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
        actions.Controls.AddRange([saveGradeButton, deleteCourseButton]);
        fields.Controls.Add(actions, 0, 3);
        fields.SetColumnSpan(actions, 4);
        group.Controls.Add(fields);
        return group;
    }

    private TableLayoutPanel CreateSearchLayout(FlowLayoutPanel connectionPanel)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            Padding = new Padding(0, 4, 0, 8),
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label
        {
            Text = "Tra cứu:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.PlaceholderText = "Mã SV, họ tên, lớp hoặc môn học...";
        layout.Controls.Add(searchTextBox, 1, 0);
        layout.Controls.Add(connectionPanel, 2, 0);
        clearSelectionButton.Text = "Bỏ chọn / làm mới";
        clearSelectionButton.Dock = DockStyle.Fill;
        clearSelectionButton.Margin = new Padding(8, 0, 0, 0);
        layout.Controls.Add(clearSelectionButton, 3, 0);
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.AutoEllipsis = true;
        statusLabel.TextAlign = ContentAlignment.MiddleRight;
        statusLabel.ForeColor = Color.FromArgb(80, 80, 80);
        statusLabel.Margin = new Padding(6, 0, 2, 0);
        layout.Controls.Add(statusLabel, 4, 0);
        return layout;
    }

    private SplitContainer CreateDataLayout()
    {
        dataSplitContainer.Dock = DockStyle.Fill;
        dataSplitContainer.Orientation = Orientation.Vertical;
        dataSplitContainer.Size = new Size(1600, 600);
        dataSplitContainer.SplitterDistance = 700;

        ConfigureStudentsGrid();
        ConfigureGradesGrid();
        dataSplitContainer.Panel1.Controls.Add(
            CreateGridSection("Danh sách sinh viên", studentsGrid));
        dataSplitContainer.Panel2.Controls.Add(
            CreateGridSection("Bảng điểm môn học của sinh viên đang chọn", gradesGrid));
        return dataSplitContainer;
    }

    private void ConfigureStudentsGrid()
    {
        ConfigureGrid(studentsGrid);
        studentsGrid.AutoGenerateColumns = false;
        AddGridColumn(studentsGrid, "StudentId", "Mã SV", fillWeight: 60);
        AddGridColumn(studentsGrid, "FullName", "Họ tên", fillWeight: 120);
        AddGridColumn(studentsGrid, "ClassName", "Lớp", fillWeight: 60);
        AddGridColumn(studentsGrid, "CourseCount", "Số môn", fillWeight: 50);
        AddGridColumn(studentsGrid, "GPA", "GPA (4.0)", fillWeight: 80);
        AddGridColumn(studentsGrid, "Rank", "Xếp hạng", fillWeight: 55);
        AddGridColumn(studentsGrid, "Scholarship", "Học bổng", fillWeight: 80);
    }

    private void ConfigureGradesGrid()
    {
        ConfigureGrid(gradesGrid);
        gradesGrid.AutoGenerateColumns = false;
        AddGridColumn(gradesGrid, "CourseName", "Môn học", fillWeight: 75);
        AddGridColumn(gradesGrid, "CreditCount", "Tín chỉ", fillWeight: 45);
        AddGridColumn(gradesGrid, "AttendanceScore", "Chuyên cần", fillWeight: 55);
        AddGridColumn(gradesGrid, "MidtermScore", "Giữa kỳ", fillWeight: 55);
        AddGridColumn(gradesGrid, "FinalScore", "Cuối kỳ", fillWeight: 55);
        AddGridColumn(gradesGrid, "CourseScore", "Điểm học phần", fillWeight: 65);
    }

    private static void AddGridColumn(
        DataGridView grid,
        string name,
        string headerText,
        int fillWeight)
    {
        grid.Columns.Add(name, headerText);
        grid.Columns[name]!.DataPropertyName = name;
        grid.Columns[name]!.FillWeight = fillWeight;
    }

    private static void AddLabeledInput(
        TableLayoutPanel layout,
        string labelText,
        Control input,
        int labelColumn,
        int row)
    {
        layout.Controls.Add(new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, labelColumn, row);
        input.Dock = DockStyle.Fill;
        layout.Controls.Add(input, labelColumn + 1, row);
    }

    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.AutoSize = true;
        button.MinimumSize = new Size(92, 32);
        button.Margin = new Padding(3, 5, 6, 3);
    }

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

    private static Control CreateGridSection(string title, DataGridView grid)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 4, 0, 4),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        return layout;
    }
}
