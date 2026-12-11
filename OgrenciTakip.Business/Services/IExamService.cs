namespace OgrenciTakip.Business.Services;

public sealed record ExamResultItem(
    int Id,
    string StudentName,
    string StudentNumber,
    DateTime ExamDate,
    string ExamName,
    string ExamType,
    int CorrectCount,
    int WrongCount,
    int BlankCount,
    double NetScore);

public interface IExamService
{
    IReadOnlyList<ExamResultItem> GetResults(UserSession session);
    OperationResult AddResult(UserSession session, string examName, string examType, DateTime date, int correct, int wrong, int blank);
    OperationResult DeleteResult(UserSession session, int resultId);
}
