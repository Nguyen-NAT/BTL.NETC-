using System.Data;
using System.Globalization;

namespace BTL.NETC_;

internal sealed class BUS
{
    private readonly DAL _dal;

    public BUS(DAL dal)
    {
        _dal = dal;
    }

    public Task InitializeAsync()
    {
        // tạo các bảng(table của sql) nếu chưa tồn tại
        return _dal.CreateTablesAsync();
    }

    public DataTable LoadClasses()
    {
        return _dal.LoadClasses();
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

        if (!TryParseScore(attendanceScoreText, out var attendanceScore)
            || !TryParseScore(midtermScoreText, out var midtermScore)
            || !TryParseScore(finalScoreText, out var finalScore))
        {
            throw new ArgumentException("Cả ba đầu điểm phải là số từ 0 đến 10.");
        }

        await _dal.SaveGradeAsync(
            studentId,
            courseName,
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
        if (!TryParseScore(attendanceScoreText, out var attendanceScore)
            || !TryParseScore(midtermScoreText, out var midtermScore)
            || !TryParseScore(finalScoreText, out var finalScore))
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
        return decimal.TryParse(
                text.Trim().Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out score)
            && score is >= 0 and <= 10;
    }
}
