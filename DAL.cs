using System.Data;
using Microsoft.Data.SqlClient;

namespace BTL.NETC_;

class DAL
{
    private readonly SqlConnection _connection;

    public DAL(SqlConnection connection)
    {
        _connection = connection;
    }


    public async Task CreateTablesAsync()
    {
        const string query = """
            IF OBJECT_ID('dbo.Lop', 'U') IS NULL
                CREATE TABLE dbo.Lop
                (
                    MaLop INT IDENTITY(1,1) NOT NULL
                        CONSTRAINT KhoaChinh_Lop PRIMARY KEY,
                    TenLop NVARCHAR(100) NOT NULL
                        CONSTRAINT RangBuocDuyNhat_Lop_TenLop UNIQUE
                );

            IF OBJECT_ID('dbo.SinhVien', 'U') IS NULL
                CREATE TABLE dbo.SinhVien
                (
                    MaSinhVien NVARCHAR(50) NOT NULL
                        CONSTRAINT KhoaChinh_SinhVien PRIMARY KEY,
                    HoTen NVARCHAR(150) NOT NULL,
                    MaLop INT NOT NULL
                        CONSTRAINT KhoaNgoai_SinhVien_Lop REFERENCES dbo.Lop(MaLop)
                );

            IF OBJECT_ID('dbo.MonHoc', 'U') IS NULL
                CREATE TABLE dbo.MonHoc
                (
                    MaMonHoc INT IDENTITY(1,1) NOT NULL
                        CONSTRAINT KhoaChinh_MonHoc PRIMARY KEY,
                    SoTinChi INT NOT NULL
                        CONSTRAINT RangBuoc_MonHoc_SoTinChi
                        CHECK (SoTinChi BETWEEN 1 AND 10),
                    TenMonHoc NVARCHAR(150) NOT NULL
                        CONSTRAINT RangBuocDuyNhat_MonHoc_TenMonHoc UNIQUE
                );

            IF OBJECT_ID('dbo.Diem', 'U') IS NULL
                CREATE TABLE dbo.Diem
                (
                    MaSinhVien NVARCHAR(50) NOT NULL,
                    MaMonHoc INT NOT NULL,
                    DiemChuyenCan DECIMAL(4,2) NOT NULL
                        CONSTRAINT RangBuoc_Diem_DiemChuyenCan
                        CHECK (DiemChuyenCan BETWEEN 0 AND 10),
                    DiemGiuaKy DECIMAL(4,2) NOT NULL
                        CONSTRAINT RangBuoc_Diem_DiemGiuaKy
                        CHECK (DiemGiuaKy BETWEEN 0 AND 10),
                    DiemCuoiKy DECIMAL(4,2) NOT NULL
                        CONSTRAINT RangBuoc_Diem_DiemCuoiKy
                        CHECK (DiemCuoiKy BETWEEN 0 AND 10),
                    DiemHocPhan AS CAST(ROUND(
                        DiemChuyenCan * 0.10
                        + DiemGiuaKy * 0.30
                        + DiemCuoiKy * 0.60, 2) AS DECIMAL(4,2)) PERSISTED,
                    CONSTRAINT KhoaChinh_Diem PRIMARY KEY (MaSinhVien, MaMonHoc),
                    CONSTRAINT KhoaNgoai_Diem_SinhVien FOREIGN KEY (MaSinhVien)
                        REFERENCES dbo.SinhVien(MaSinhVien)
                        ON UPDATE CASCADE ON DELETE CASCADE,
                    CONSTRAINT KhoaNgoai_Diem_MonHoc FOREIGN KEY (MaMonHoc)
                        REFERENCES dbo.MonHoc(MaMonHoc)
                        ON DELETE CASCADE
                );

            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        await command.ExecuteNonQueryAsync();
    }

    public DataTable LoadClasses()
    {
        const string query = """
            SELECT MaLop AS ClassId, TenLop AS ClassName
            FROM dbo.Lop
            ORDER BY TenLop;
            """;

        var classes = new DataTable();
        using var adapter = new SqlDataAdapter(query, GetOpenConnection());
        adapter.Fill(classes);
        return classes;
    }

    public DataTable LoadCourses()
    {
        const string query = """
            SELECT TenMonHoc AS CourseName, SoTinChi AS CreditCount
            FROM dbo.MonHoc
            ORDER BY TenMonHoc;
            """;

        var courses = new DataTable();
        using var adapter = new SqlDataAdapter(query, GetOpenConnection());
        adapter.Fill(courses);
        return courses;
    }

    public DataTable LoadStudents(string searchText)
    {
        const string query = """
            WITH StudentScores AS
            (
                SELECT
                    s.MaSinhVien AS StudentId,
                    s.HoTen AS FullName,
                    l.TenLop AS ClassName,
                    COUNT(d.MaMonHoc) AS CourseCount,
                    CASE
                        WHEN COUNT(d.MaMonHoc) > 0
                            AND COUNT(m.SoTinChi) = COUNT(d.MaMonHoc)
                        THEN SUM(d.DiemHocPhan * m.SoTinChi)
                            / NULLIF(SUM(m.SoTinChi), 0)
                    END AS WeightedAverage,
                    CASE
                        WHEN COUNT(d.MaMonHoc) > 0
                            AND AVG(d.DiemHocPhan) >= 8.5
                            AND MIN(d.DiemHocPhan) >= 5.0
                        THEN N'Đề xuất'
                        ELSE N'Không đề xuất'
                    END AS Scholarship
                FROM dbo.SinhVien AS s
                INNER JOIN dbo.Lop AS l ON l.MaLop = s.MaLop
                LEFT JOIN dbo.Diem AS d ON d.MaSinhVien = s.MaSinhVien
                LEFT JOIN dbo.MonHoc AS m ON m.MaMonHoc = d.MaMonHoc
                GROUP BY s.MaSinhVien, s.HoTen, l.TenLop
            ),
            RankedStudents AS
            (
                SELECT
                    *,
                    CAST(WeightedAverage * 0.4 AS DECIMAL(3,2)) AS GPA,
                    CASE WHEN WeightedAverage IS NOT NULL THEN
                        ROW_NUMBER() OVER
                        (
                            ORDER BY
                                CASE WHEN WeightedAverage IS NULL THEN 1 ELSE 0 END,
                                WeightedAverage DESC,
                                StudentId
                        )
                    END AS RankNumber
                FROM StudentScores
            )
            SELECT
                StudentId,
                FullName,
                ClassName,
                CourseCount,
                GPA,
                CASE
                    WHEN RankNumber IS NULL THEN N''
                    ELSE N'Hạng ' + CONVERT(NVARCHAR(10), RankNumber)
                END AS [Rank],
                Scholarship
            FROM RankedStudents
            WHERE @SearchPattern = N'%%'
                OR StudentId LIKE @SearchPattern
                OR FullName LIKE @SearchPattern
                OR ClassName LIKE @SearchPattern
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.Diem AS diem
                    INNER JOIN dbo.MonHoc AS monHoc
                        ON monHoc.MaMonHoc = diem.MaMonHoc
                    WHERE diem.MaSinhVien = RankedStudents.StudentId
                        AND monHoc.TenMonHoc LIKE @SearchPattern
                )
            ORDER BY
                CASE WHEN WeightedAverage IS NULL THEN 1 ELSE 0 END,
                WeightedAverage DESC,
                StudentId;
            """;

        var students = new DataTable();
        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 4000).Value =
            $"%{searchText.Trim()}%";
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(students);
        return students;
    }

    public DataTable LoadGrades(string studentId)
    {
        const string query = """
            SELECT
                m.TenMonHoc AS CourseName,
                d.DiemChuyenCan AS AttendanceScore,
                d.DiemGiuaKy AS MidtermScore,
                d.DiemCuoiKy AS FinalScore,
                d.DiemHocPhan AS CourseScore,
                m.SoTinChi AS CreditCount
            FROM dbo.Diem AS d
            INNER JOIN dbo.MonHoc AS m ON m.MaMonHoc = d.MaMonHoc
            WHERE d.MaSinhVien = @StudentId
            ORDER BY m.TenMonHoc;
            """;

        var grades = new DataTable();
        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(grades);
        return grades;
    }

    public async Task<int> GetOrCreateClassIdAsync(string className)
    {
        const string query = """
            IF NOT EXISTS
            (
                SELECT 1 FROM dbo.Lop WHERE TenLop = @ClassName
            )
                INSERT INTO dbo.Lop (TenLop) VALUES (@ClassName);

            SELECT MaLop
            FROM dbo.Lop
            WHERE TenLop = @ClassName;
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@ClassName", SqlDbType.NVarChar, 100).Value = className;
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task AddStudentAsync(
        string studentId,
        string fullName,
        int classId)
    {
        const string query = """
            INSERT INTO dbo.SinhVien (MaSinhVien, HoTen, MaLop)
            VALUES (@StudentId, @FullName, @ClassId);
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        AddStudentParameters(command, studentId, fullName, classId);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateStudentAsync(
        string originalStudentId,
        string studentId,
        string fullName,
        int classId)
    {
        const string query = """
            UPDATE dbo.SinhVien
            SET MaSinhVien = @StudentId, HoTen = @FullName, MaLop = @ClassId
            WHERE MaSinhVien = @OriginalStudentId;
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        AddStudentParameters(command, studentId, fullName, classId);
        command.Parameters.Add("@OriginalStudentId", SqlDbType.NVarChar, 50).Value =
            originalStudentId;
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteStudentAsync(string studentId)
    {
        using var command = new SqlCommand(
            "DELETE FROM dbo.SinhVien WHERE MaSinhVien = @StudentId;",
            GetOpenConnection());
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        await command.ExecuteNonQueryAsync();
    }

    public async Task SaveGradeAsync(
        string studentId,
        string courseName,
        int credits,
        decimal attendanceScore,
        decimal midtermScore,
        decimal finalScore)
    {
        const string query = """
            IF EXISTS (SELECT 1 FROM dbo.MonHoc WHERE TenMonHoc = @CourseName)
                UPDATE dbo.MonHoc
                SET SoTinChi = @SoTinChi
                WHERE TenMonHoc = @CourseName;
            ELSE
                INSERT INTO dbo.MonHoc (TenMonHoc, SoTinChi)
                VALUES (@CourseName, @SoTinChi);

            DECLARE @MaMonHoc INT;
            SELECT @MaMonHoc = MaMonHoc
            FROM dbo.MonHoc
            WHERE TenMonHoc = @CourseName;

            IF EXISTS
            (
                SELECT 1 FROM dbo.Diem
                WHERE MaSinhVien = @StudentId AND MaMonHoc = @MaMonHoc
            )
                UPDATE dbo.Diem
                SET DiemChuyenCan = @AttendanceScore,
                    DiemGiuaKy = @MidtermScore,
                    DiemCuoiKy = @FinalScore
                WHERE MaSinhVien = @StudentId AND MaMonHoc = @MaMonHoc;
            ELSE
                INSERT INTO dbo.Diem
                    (MaSinhVien, MaMonHoc, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy)
                VALUES
                    (@StudentId, @MaMonHoc, @AttendanceScore, @MidtermScore, @FinalScore);
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 150).Value = courseName;
        command.Parameters.Add("@SoTinChi", SqlDbType.Int).Value = credits;
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        AddScoreParameter(command, "@AttendanceScore", attendanceScore);
        AddScoreParameter(command, "@MidtermScore", midtermScore);
        AddScoreParameter(command, "@FinalScore", finalScore);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteCourseGradeAsync(string studentId, string courseName)
    {
        const string query = """
            DELETE d
            FROM dbo.Diem AS d
            INNER JOIN dbo.MonHoc AS m ON m.MaMonHoc = d.MaMonHoc
            WHERE d.MaSinhVien = @StudentId AND m.TenMonHoc = @CourseName;

            DELETE m
            FROM dbo.MonHoc AS m
            WHERE m.TenMonHoc = @CourseName
                AND NOT EXISTS
                (
                    SELECT 1 FROM dbo.Diem WHERE MaMonHoc = m.MaMonHoc
                );
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 150).Value = courseName;
        await command.ExecuteNonQueryAsync();
    }

    private SqlConnection GetOpenConnection()
    {
        if (_connection.State == ConnectionState.Open)
        {
            return _connection;
        }

        throw new InvalidOperationException("Vui lòng kết nối SQL Server trước.");
    }

    private static void AddStudentParameters(
        SqlCommand command,
        string studentId,
        string fullName,
        int classId)
    {
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value = fullName;
        command.Parameters.Add("@ClassId", SqlDbType.Int).Value = classId;
    }

    private static void AddScoreParameter(SqlCommand command, string name, decimal score)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 4;
        parameter.Scale = 2;
        parameter.Value = score;
    }

}
