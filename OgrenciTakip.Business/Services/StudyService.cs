using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business.Services;

public class StudyService : IStudyService
{
    private readonly AppDbContext _db;

    public StudyService(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<StudyLogItem> GetLogs(int userId)
    {
        return _db.StudyLogs
            .Where(l => l.StudentProfile.UserId == userId)
            .OrderByDescending(l => l.StudyDate)
            .ThenByDescending(l => l.Id)
            .Select(l => new StudyLogItem(l.Id, l.StudyDate, l.Topic.Course.Name, l.Topic.Name,
                                          l.Minutes, l.QuestionsSolved, l.Note))
            .ToList();
    }

    public OperationResult AddLog(int userId, int topicId, DateTime date, int minutes, int questionsSolved, string? note)
    {
        var profile = _db.StudentProfiles.FirstOrDefault(s => s.UserId == userId);
        if (profile is null)
            return new OperationResult(false, "Bu kullanıcının öğrenci profili yok.");
        if (!_db.Topics.Any(t => t.Id == topicId))
            return new OperationResult(false, "Konu bulunamadı.");
        if (minutes < 1 || minutes > 1440)
            return new OperationResult(false, "Süre 1 ile 1440 dakika arasında olmalı.");
        if (questionsSolved < 0)
            return new OperationResult(false, "Soru sayısı negatif olamaz.");
        if (date.Date > DateTime.Today)
            return new OperationResult(false, "Gelecek tarihli çalışma kaydı girilemez.");

        _db.StudyLogs.Add(new StudyLog
        {
            StudentProfileId = profile.Id,
            TopicId = topicId,
            StudyDate = date.Date,
            Minutes = minutes,
            QuestionsSolved = questionsSolved,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
        });
        _db.SaveChanges();
        return new OperationResult(true, "Çalışma kaydedildi.");
    }
}
