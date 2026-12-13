using System.Data;
using Microsoft.Data.SqlClient;

namespace BTL.NETC_;

internal sealed class DAL
{
    private readonly SqlConnection _connection;

    public DAL(SqlConnection connection)
    {
        _connection = connection;
    }


    // function này sẽ tạo các bảng nếu chưa tồn tại, hoặc cập nhật các bảng nếu có thay đổi về cấu trúc
    public async Task CreateTablesAsync()
    {
        const string query = """
            IF OBJECT_ID(N'dbo.Classes', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Classes
                (
                    ClassId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    ClassName NVARCHAR(100) NOT NULL UNIQUE
                );
            END;

            IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Students
                (
                    StudentId NVARCHAR(50) NOT NULL PRIMARY KEY,
                    FullName NVARCHAR(150) NOT NULL,
                    ClassId INT NOT NULL,
                    FOREIGN KEY (ClassId) REFERENCES dbo.Classes(ClassId)
                );
            END
            ELSE IF COL_LENGTH(N'dbo.Students', N'ClassId') IS NULL

            BEGIN
                EXEC(N'
                    INSERT INTO dbo.Classes (ClassName)
                    SELECT DISTINCT LTRIM(RTRIM(s.ClassName))
                    FROM dbo.Students AS s
                    WHERE NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Classes AS c
                        WHERE c.ClassName = LTRIM(RTRIM(s.ClassName))
                    );');
                EXEC(N'ALTER TABLE dbo.Students ADD ClassId INT NULL;');
                EXEC(N'
                    UPDATE s
                    SET ClassId = c.ClassId
                    FROM dbo.Students AS s
                    INNER JOIN dbo.Classes AS c
                        ON c.ClassName = LTRIM(RTRIM(s.ClassName));');
                EXEC(N'ALTER TABLE dbo.Students ALTER COLUMN ClassId INT NOT NULL;');
                EXEC(N'
                    ALTER TABLE dbo.Students
                        ADD CONSTRAINT FK_Students_Classes
                        FOREIGN KEY (ClassId) REFERENCES dbo.Classes(ClassId);');
                EXEC(N'ALTER TABLE dbo.Students DROP COLUMN ClassName;');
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
                    AttendanceScore DECIMAL(4,2) NOT NULL
                        CONSTRAINT CK_Grades_AttendanceScore CHECK (AttendanceScore BETWEEN 0 AND 10),
                    MidtermScore DECIMAL(4,2) NOT NULL
                        CONSTRAINT CK_Grades_MidtermScore CHECK (MidtermScore BETWEEN 0 AND 10),
                    FinalScore DECIMAL(4,2) NOT NULL
                        CONSTRAINT CK_Grades_FinalScore CHECK (FinalScore BETWEEN 0 AND 10),
                    CourseScore AS CAST(ROUND(
                        AttendanceScore * 0.10
                        + MidtermScore * 0.30
                        + FinalScore * 0.60, 2) AS DECIMAL(4,2)) PERSISTED,
                    PRIMARY KEY (StudentId, CourseId),
                    FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId)
                        ON UPDATE CASCADE ON DELETE CASCADE,
                    FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId)
                        ON DELETE CASCADE
                );
            END
            ELSE IF COL_LENGTH(N'dbo.Grades', N'AttendanceScore') IS NULL

            BEGIN
                DECLARE @ScoreConstraint SYSNAME;
                SELECT @ScoreConstraint = name
                FROM sys.check_constraints
                WHERE parent_object_id = OBJECT_ID(N'dbo.Grades')
                    AND definition LIKE N'%Score%';

                IF @ScoreConstraint IS NOT NULL
                BEGIN
                    DECLARE @DropConstraintSql NVARCHAR(MAX);
                    SET @DropConstraintSql =
                        N'ALTER TABLE dbo.Grades DROP CONSTRAINT '
                        + QUOTENAME(@ScoreConstraint);
                    EXEC(@DropConstraintSql);
                END;

                EXEC(N'
                    ALTER TABLE dbo.Grades
                        ADD AttendanceScore DECIMAL(4,2) NULL,
                            MidtermScore DECIMAL(4,2) NULL,
                            FinalScore DECIMAL(4,2) NULL;');
                EXEC(N'
                    UPDATE dbo.Grades
                    SET AttendanceScore = Score,
                        MidtermScore = Score,
                        FinalScore = Score;');
                EXEC(N'ALTER TABLE dbo.Grades ALTER COLUMN AttendanceScore DECIMAL(4,2) NOT NULL;');
                EXEC(N'ALTER TABLE dbo.Grades ALTER COLUMN MidtermScore DECIMAL(4,2) NOT NULL;');
                EXEC(N'ALTER TABLE dbo.Grades ALTER COLUMN FinalScore DECIMAL(4,2) NOT NULL;');
                EXEC(N'
                    ALTER TABLE dbo.Grades
                        ADD CONSTRAINT CK_Grades_AttendanceScore
                            CHECK (AttendanceScore BETWEEN 0 AND 10),
                            CONSTRAINT CK_Grades_MidtermScore
                            CHECK (MidtermScore BETWEEN 0 AND 10),
                            CONSTRAINT CK_Grades_FinalScore
                            CHECK (FinalScore BETWEEN 0 AND 10);');
                EXEC(N'ALTER TABLE dbo.Grades DROP COLUMN Score;');
                EXEC(N'
                    ALTER TABLE dbo.Grades
                        ADD CourseScore AS CAST(ROUND(
                            AttendanceScore * 0.10
                            + MidtermScore * 0.30
                            + FinalScore * 0.60, 2) AS DECIMAL(4,2)) PERSISTED;');
            END;
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        await command.ExecuteNonQueryAsync();
    }

    // function này sẽ load danh sách các lớp học từ bảng Classes   
    public DataTable LoadClasses()
    {
        // chỉ là query đơn giảm lấy hết các lớp học từ bảng Classes, sắp xếp theo tên lớp  và trả kết quả dưới dạng DataTable
        const string query = """
            SELECT ClassId, ClassName
            FROM dbo.Classes
            ORDER BY ClassName;
            """;

        var classes = new DataTable();
        using var adapter = new SqlDataAdapter(query, GetOpenConnection());
        adapter.Fill(classes);
        return classes;
    }

    public DataTable LoadStudents(string searchText)
    {
        const string query = """
            SELECT
                s.StudentId,
                s.FullName,
                c.ClassName,
                COUNT(g.CourseId) AS CourseCount,
                CAST(AVG(g.CourseScore) AS DECIMAL(4,2)) AS AverageScore,
                CAST(N'' AS NVARCHAR(30)) AS [Rank],
                CASE
                    WHEN COUNT(g.CourseId) > 0
                        AND AVG(g.CourseScore) >= 8.5
                        AND MIN(g.CourseScore) >= 5.0
                    THEN N'Đề xuất'
                    ELSE N'Không đề xuất'
                END AS Scholarship
            FROM dbo.Students AS s
            INNER JOIN dbo.Classes AS c ON c.ClassId = s.ClassId
            LEFT JOIN dbo.Grades AS g ON g.StudentId = s.StudentId
            WHERE @SearchPattern = N'%%'
                OR s.StudentId LIKE @SearchPattern
                OR s.FullName LIKE @SearchPattern
                OR c.ClassName LIKE @SearchPattern
                OR EXISTS
                (
                    SELECT 1
                    FROM dbo.Grades AS sg
                    INNER JOIN dbo.Courses AS course ON course.CourseId = sg.CourseId
                    WHERE sg.StudentId = s.StudentId
                        AND course.CourseName LIKE @SearchPattern
                )
            GROUP BY s.StudentId, s.FullName, c.ClassName
            ORDER BY
                CASE WHEN COUNT(g.CourseId) = 0 THEN 1 ELSE 0 END,
                AVG(g.CourseScore) DESC;
            """;

        var students = new DataTable();
        using var adapter = new SqlDataAdapter(query, GetOpenConnection());
        adapter.SelectCommand!.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 4000).Value =
            $"%{searchText.Trim()}%";
        adapter.Fill(students);
        return students;
    }

    public DataTable LoadGrades(string studentId)
    {
        const string query = """
            SELECT
                c.CourseName,
                g.AttendanceScore,
                g.MidtermScore,
                g.FinalScore,
                g.CourseScore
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
        return grades;
    }

    public async Task<int> GetOrCreateClassIdAsync(string className)
    {
        const string query = """
            IF NOT EXISTS
            (
                SELECT 1 FROM dbo.Classes WHERE ClassName = @ClassName
            )
                INSERT INTO dbo.Classes (ClassName) VALUES (@ClassName);

            SELECT ClassId
            FROM dbo.Classes
            WHERE ClassName = @ClassName;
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
            INSERT INTO dbo.Students (StudentId, FullName, ClassId)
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
            UPDATE dbo.Students
            SET StudentId = @StudentId, FullName = @FullName, ClassId = @ClassId
            WHERE StudentId = @OriginalStudentId;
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
            "DELETE FROM dbo.Students WHERE StudentId = @StudentId;",
            GetOpenConnection());
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        await command.ExecuteNonQueryAsync();
    }

    public async Task SaveGradeAsync(
        string studentId,
        string courseName,
        decimal attendanceScore,
        decimal midtermScore,
        decimal finalScore)
    {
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
                SET AttendanceScore = @AttendanceScore,
                    MidtermScore = @MidtermScore,
                    FinalScore = @FinalScore
                WHERE StudentId = @StudentId AND CourseId = @CourseId;
            ELSE
                INSERT INTO dbo.Grades
                    (StudentId, CourseId, AttendanceScore, MidtermScore, FinalScore)
                VALUES
                    (@StudentId, @CourseId, @AttendanceScore, @MidtermScore, @FinalScore);
            """;

        using var command = new SqlCommand(query, GetOpenConnection());
        command.Parameters.Add("@CourseName", SqlDbType.NVarChar, 150).Value = courseName;
        command.Parameters.Add("@StudentId", SqlDbType.NVarChar, 50).Value = studentId;
        AddScoreParameter(command, "@AttendanceScore", attendanceScore);
        AddScoreParameter(command, "@MidtermScore", midtermScore);
        AddScoreParameter(command, "@FinalScore", finalScore);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteCourseGradeAsync(string studentId, string courseName)
    {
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
