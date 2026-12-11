namespace OgrenciTakip.Business.Services;

public sealed record StudyLogItem(int Id, DateTime StudyDate, string Course, string Topic, int Minutes, int QuestionsSolved, string? Note);

public interface IStudyService
{
    IReadOnlyList<StudyLogItem> GetLogs(int userId);
    OperationResult AddLog(int userId, int topicId, DateTime date, int minutes, int questionsSolved, string? note);
}
