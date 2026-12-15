using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace BTL.NETC_;

class BUS
{
    private readonly DAL _dal;

    public BUS(SqlConnection connection)
    {
        _dal = new DAL(connection);
    }

    public Task InitializeAsync()
    {
        return _dal.CreateTablesAsync();
    }

    public DataTable LoadClasses()
    {
        return _dal.LoadClasses();
    }

    public DataTable LoadCourses()
    {
        return _dal.LoadCourses();
    }

    public DataTable LoadStudents(string searchText)
    {
        return _dal.LoadStudents(searchText);
    }

    public DataTable LoadGrades(string studentId)
    {
        return _dal.LoadGrades(studentId);
    }

    public async Task AddStudentAsync(string studentId, string fullName, string className)
    {
        ValidateStudent(studentId, fullName, className);
        var classId = await _dal.GetOrCreateClassIdAsync(className);
        await _dal.AddStudentAsync(studentId, fullName, classId);
    }

    public async Task UpdateStudentAsync(
        string originalStudentId,
        string studentId,
        string fullName,
        string className)
    {
        ValidateStudent(studentId, fullName, className);
        var classId = await _dal.GetOrCreateClassIdAsync(className);
        await _dal.UpdateStudentAsync(originalStudentId, studentId, fullName, classId);
    }

    public Task DeleteStudentAsync(string studentId)
    {
        return _dal.DeleteStudentAsync(studentId);
    }

    public async Task SaveGradeAsync(
        string studentId,
        string courseName,
        string creditsText,
        string attendanceScoreText,
        string midtermScoreText,
        string finalScoreText)
    {
        if (string.IsNullOrWhiteSpace(studentId))
        {
            throw new ArgumentException("Vui lòng chọn sinh viên trước khi lưu điểm.");
        }

        courseName = courseName.Trim();
        if (courseName.Length == 0 || courseName.Length > 150)
        {
            throw new ArgumentException("Tên môn học không hợp lệ.");
        }

        if (TryParseCredits(creditsText, out var credits) == false)
        {
            throw new ArgumentException("Số tín chỉ phải là số nguyên từ 1 đến 10.");
        }

        if (TryParseScore(attendanceScoreText, out var attendanceScore) == false)
        {
            throw new ArgumentException("Cả ba đầu điểm phải là số từ 0 đến 10.");
        }

        if (TryParseScore(midtermScoreText, out var midtermScore) == false)
        {
            throw new ArgumentException("Cả ba đầu điểm phải là số từ 0 đến 10.");
        }

        if (TryParseScore(finalScoreText, out var finalScore) == false)
        {
            throw new ArgumentException("Cả ba đầu điểm phải là số từ 0 đến 10.");
        }

        await _dal.SaveGradeAsync(
            studentId,
            courseName,
            credits,
            attendanceScore,
            midtermScore,
            finalScore);
    }

    public Task DeleteCourseGradeAsync(string studentId, string courseName)
    {
        return _dal.DeleteCourseGradeAsync(studentId, courseName);
    }

    public decimal? CalculateCourseScore(
        string attendanceScoreText,
        string midtermScoreText,
        string finalScoreText)
    {
        if (TryParseScore(attendanceScoreText, out var attendanceScore) == false)
        {
            return null;
        }

        if (TryParseScore(midtermScoreText, out var midtermScore) == false)
        {
            return null;
        }

        if (TryParseScore(finalScoreText, out var finalScore) == false)
        {
            return null;
        }

        return Math.Round(
            attendanceScore * 0.10m + midtermScore * 0.30m + finalScore * 0.60m,
            2,
            MidpointRounding.AwayFromZero);
    }

    private static void ValidateStudent(string studentId, string fullName, string className)
    {
        if (studentId.Length == 0 || studentId.Length > 50
            || fullName.Length == 0 || fullName.Length > 150
            || className.Length == 0 || className.Length > 100)
        {
            throw new ArgumentException(
                "Mã SV, họ tên và lớp là bắt buộc hoặc vượt quá độ dài cho phép.");
        }
    }

    private static bool TryParseScore(string text, out decimal score)
    {
        string normalizedText = text.Trim().Replace(',', '.');
        bool parsed = decimal.TryParse(
                normalizedText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out score);

        if (parsed == false)
        {
            return false;
        }

        if (score < 0)
        {
            return false;
        }

        if (score > 10)
        {
            return false;
        }

        return true;
    }

    private static bool TryParseCredits(string text, out int credits)
    {
        bool parsed = int.TryParse(
            text.Trim(),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out credits);

        return parsed && credits is >= 1 and <= 10;
    }

}
