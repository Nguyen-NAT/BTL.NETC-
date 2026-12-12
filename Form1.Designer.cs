namespace BTL.NETC_;

partial class Form1
{
    private Button connectButton;
    private Button disconnectButton;

    private TextBox txtMaSinhVien = null!;
    private TextBox txtHoTen = null!;
    private TextBox txtLop = null!;
    private TextBox txtMonHoc = null!;
    private TextBox txtDiem = null!;
    private TextBox txtTraCuu = null!;
    private ComboBox cboSapXepDiem = null!;
    private DataGridView dgvSinhVien = null!;
    private DataGridView dgvDiem = null!;
    private Button btnThemSinhVien = null!;
    private Button btnCapNhatSinhVien = null!;
    private Button btnXoaSinhVien = null!;
    private Button btnLuuDiem = null!;
    private Button btnXoaMonHoc = null!;
    private SplitContainer khungDanhSach = null!;

    private void InitializeComponent()
    {
        connectButton = new Button();
        disconnectButton = new Button();
        var buttonPanel = new FlowLayoutPanel();

        SuspendLayout();

        connectButton.AutoSize = true;
        connectButton.Text = "Kết nối";

        disconnectButton.AutoSize = true;
        disconnectButton.Enabled = false;
        disconnectButton.Text = "Ngắt kết nối";

        buttonPanel.AutoSize = true;
        buttonPanel.Controls.Add(connectButton);
        buttonPanel.Controls.Add(disconnectButton);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.FlowDirection = FlowDirection.LeftToRight;
        buttonPanel.Padding = new Padding(24);
        buttonPanel.WrapContents = false;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(280, 100);
        Controls.Add(buttonPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kết nối SQL Server";

        ResumeLayout(false);


        txtMaSinhVien = new TextBox();
        txtHoTen = new TextBox();
        txtLop = new TextBox();
        txtMonHoc = new TextBox();
        txtDiem = new TextBox();
        txtTraCuu = new TextBox();
        cboSapXepDiem = new ComboBox();
        dgvSinhVien = new DataGridView();
        dgvDiem = new DataGridView();
        btnThemSinhVien = new Button();
        btnCapNhatSinhVien = new Button();
        btnXoaSinhVien = new Button();
        btnLuuDiem = new Button();
        btnXoaMonHoc = new Button();
        khungDanhSach = new SplitContainer();

        SuspendLayout();

        Text = "Quản lý điểm sinh viên";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 720);
        Size = new Size(1250, 820);
        Font = new Font("Segoe UI", 9F);

        var khungChinh = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 4,
        };
        khungChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        khungChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
        khungChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        khungChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(khungChinh);

        var phanDau = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
        };
        phanDau.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        phanDau.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        phanDau.Controls.Add(new Label
        {
            Text = "QUẢN LÝ ĐIỂM SINH VIÊN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 78, 121),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        phanDau.Controls.Add(new Label
        {
            Text = "Học bổng đề xuất: điểm trung bình từ 8,5 trở lên và không có môn dưới 5,0.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(80, 80, 80),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 1);
        khungChinh.Controls.Add(phanDau, 0, 0);

        var khuNhapLieu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 4, 0, 8),
        };
        khuNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        khuNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        khungChinh.Controls.Add(khuNhapLieu, 0, 1);

        var nhomSinhVien = new GroupBox
        {
            Text = "Thông tin sinh viên",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
        };
        var truongSinhVien = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(4),
        };
        truongSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        truongSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        truongSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        truongSinhVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < 3; i++)
        {
            truongSinhVien.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        }

        ThemTruongNhap(truongSinhVien, "Mã SV:", txtMaSinhVien, 0, 0);
        ThemTruongNhap(truongSinhVien, "Họ tên:", txtHoTen, 2, 0);
        ThemTruongNhap(truongSinhVien, "Lớp:", txtLop, 0, 1);

        var nhomNutSinhVien = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = false,
        };
        CauHinhNut(btnThemSinhVien, "Thêm sinh viên");
        CauHinhNut(btnCapNhatSinhVien, "Cập nhật");
        CauHinhNut(btnXoaSinhVien, "Xóa sinh viên");
        nhomNutSinhVien.Controls.AddRange(
            [btnThemSinhVien, btnCapNhatSinhVien, btnXoaSinhVien]);
        truongSinhVien.Controls.Add(nhomNutSinhVien, 0, 2);
        truongSinhVien.SetColumnSpan(nhomNutSinhVien, 4);
        nhomSinhVien.Controls.Add(truongSinhVien);
        khuNhapLieu.Controls.Add(nhomSinhVien, 0, 0);

        var nhomMonHoc = new GroupBox
        {
            Text = "Môn học và điểm",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
        };
        var truongDiem = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            Padding = new Padding(4),
        };
        truongDiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
        truongDiem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        truongDiem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54));
        truongDiem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        truongDiem.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        truongDiem.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        ThemTruongNhap(truongDiem, "Môn học:", txtMonHoc, 0, 0);
        ThemTruongNhap(truongDiem, "Điểm:", txtDiem, 2, 0);

        var nhomNutDiem = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        CauHinhNut(btnLuuDiem, "Thêm / cập nhật điểm");
        CauHinhNut(btnXoaMonHoc, "Xóa môn");
        nhomNutDiem.Controls.AddRange([btnLuuDiem, btnXoaMonHoc]);
        truongDiem.Controls.Add(nhomNutDiem, 0, 1);
        truongDiem.SetColumnSpan(nhomNutDiem, 4);
        nhomMonHoc.Controls.Add(truongDiem);
        khuNhapLieu.Controls.Add(nhomMonHoc, 1, 0);

        var thanhTraCuu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            Padding = new Padding(0, 4, 0, 8),
        };
        thanhTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 65));
        thanhTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        thanhTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        thanhTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        thanhTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        thanhTraCuu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        thanhTraCuu.Controls.Add(new Label
        {
            Text = "Tra cứu:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        txtTraCuu.Dock = DockStyle.Fill;
        txtTraCuu.PlaceholderText = "Mã SV, họ tên, lớp hoặc môn học...";
        thanhTraCuu.Controls.Add(txtTraCuu, 1, 0);
        thanhTraCuu.Controls.Add(new Label
        {
            Text = "Sắp xếp điểm:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 2, 0);
        cboSapXepDiem.Dock = DockStyle.Fill;
        cboSapXepDiem.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSapXepDiem.Items.AddRange(["Điểm cao xuống thấp", "Điểm thấp lên cao"]);
        cboSapXepDiem.SelectedIndex = 0;
        thanhTraCuu.Controls.Add(cboSapXepDiem, 3, 0);
        var btnBoChon = new Button
        {
            Text = "Bỏ chọn / làm mới",
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 0, 0, 0),
        };
        thanhTraCuu.Controls.Add(btnBoChon, 4, 0);
        khungChinh.Controls.Add(thanhTraCuu, 0, 2);

        khungDanhSach.Dock = DockStyle.Fill;
        khungDanhSach.Orientation = Orientation.Horizontal;
        CauHinhBang(dgvSinhVien);
        CauHinhBang(dgvDiem);
        dgvSinhVien.Columns.Add("MaSinhVien", "Mã SV");
        dgvSinhVien.Columns.Add("HoTen", "Họ tên");
        dgvSinhVien.Columns.Add("Lop", "Lớp");
        dgvSinhVien.Columns.Add("SoMon", "Số môn");
        dgvSinhVien.Columns.Add("DiemTrungBinh", "Điểm trung bình");
        dgvSinhVien.Columns.Add("XepHang", "Xếp hạng");
        dgvSinhVien.Columns.Add("HocBong", "Học bổng");
        dgvSinhVien.Columns["MaSinhVien"]!.FillWeight = 70;
        dgvSinhVien.Columns["HoTen"]!.FillWeight = 150;
        dgvSinhVien.Columns["Lop"]!.FillWeight = 70;
        dgvSinhVien.Columns["SoMon"]!.FillWeight = 65;
        dgvSinhVien.Columns["DiemTrungBinh"]!.FillWeight = 90;
        dgvSinhVien.Columns["XepHang"]!.FillWeight = 70;
        dgvSinhVien.Columns["HocBong"]!.FillWeight = 90;

        dgvDiem.Columns.Add("MonHoc", "Môn học");
        dgvDiem.Columns.Add("Diem", "Điểm");
        dgvDiem.Columns["MonHoc"]!.FillWeight = 75;
        dgvDiem.Columns["Diem"]!.FillWeight = 25;

        var bangSinhVien = TaoKhungBang("Danh sách sinh viên (xếp theo điểm trung bình)", dgvSinhVien);
        var bangDiem = TaoKhungBang("Bảng điểm môn học của sinh viên đang chọn", dgvDiem);
        khungDanhSach.Panel1.Controls.Add(bangSinhVien);
        khungDanhSach.Panel2.Controls.Add(bangDiem);
        khungChinh.Controls.Add(khungDanhSach, 0, 3);

        ResumeLayout(false);
    }

    private static void ThemTruongNhap(
        TableLayoutPanel bang,
        string tenNhan,
        Control oNhap,
        int cotNhan,
        int dong)
    {
        var nhan = new Label
        {
            Text = tenNhan,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };
        oNhap.Dock = DockStyle.Fill;
        bang.Controls.Add(nhan, cotNhan, dong);
        bang.Controls.Add(oNhap, cotNhan + 1, dong);
    }

    private static void CauHinhNut(Button nut, string noiDung)
    {
        nut.Text = noiDung;
        nut.AutoSize = true;
        nut.MinimumSize = new Size(92, 32);
        nut.Margin = new Padding(3, 5, 6, 3);
    }

    private static void CauHinhBang(DataGridView bang)
    {
        bang.Dock = DockStyle.Fill;
        bang.ReadOnly = true;
        bang.AllowUserToAddRows = false;
        bang.AllowUserToDeleteRows = false;
        bang.AllowUserToResizeRows = false;
        bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        bang.MultiSelect = false;
        bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bang.RowHeadersVisible = false;
        bang.BackgroundColor = Color.White;
        bang.BorderStyle = BorderStyle.Fixed3D;
        bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    }

    private static Control TaoKhungBang(string tieuDe, DataGridView bang)
    {
        var khung = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 4, 0, 4),
        };
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        khung.Controls.Add(new Label
        {
            Text = tieuDe,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);
        khung.Controls.Add(bang, 0, 1);
        return khung;


    }
}
