using Microsoft.EntityFrameworkCore;
using OgrenciTakip.Business.Scoring;
using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business.Services;

public class ExamService : IExamService
{
    private readonly AppDbContext _db;

    public ExamService(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<ExamResultItem> GetResults(UserSession session)
    {
        var query = _db.ExamResults
            .AsNoTracking()
            .Include(x => x.StudentProfile).ThenInclude(s => s.User)
            .AsQueryable();

        if (session.IsStudent)
        {
            query = query.Where(x => x.StudentProfile.UserId == session.Id);
        }
        else if (session.IsCoach)
        {
            query = query.Where(x => x.StudentProfile.Assignments.Any(a => a.CoachId == session.Id));
        }

        return query
            .OrderByDescending(x => x.ExamDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new ExamResultItem(
                x.Id,
                x.StudentProfile.User.FullName,
                x.StudentProfile.StudentNumber,
                x.ExamDate,
                x.ExamName,
                x.ExamType,
                x.CorrectCount,
                x.WrongCount,
                x.BlankCount,
                x.NetScore))
            .ToList();
    }

    public OperationResult AddResult(UserSession session, string examName, string examType, DateTime date, int correct, int wrong, int blank)
    {
        if (!session.IsStudent)
            throw new UnauthorizedAccessException("Yalnızca öğrenci hesapları deneme sonucu girebilir.");

        var profile = _db.StudentProfiles.FirstOrDefault(s => s.UserId == session.Id);
        if (profile is null)
            return new OperationResult(false, "Öğrenci profili bulunamadı.");

        examName = (examName ?? string.Empty).Trim();
        if (examName.Length == 0)
            return new OperationResult(false, "Deneme adı boş olamaz.");
        if (date.Date > DateTime.Today)
            return new OperationResult(false, "Gelecek tarihli deneme girilemez.");
        if (correct < 0 || wrong < 0 || blank < 0)
            return new OperationResult(false, "Doğru, yanlış ve boş sayıları negatif olamaz.");
        if (correct + wrong + blank == 0)
            return new OperationResult(false, "Toplam soru sayısı en az 1 olmalıdır.");

        var strategy = ExamScoringFactory.Resolve(examType);
        double net = strategy.CalculateNet(correct, wrong);

        _db.ExamResults.Add(new ExamResult
        {
            StudentProfileId = profile.Id,
            ExamName = examName,
            ExamType = strategy.ExamType,
            ExamDate = date.Date,
            CorrectCount = correct,
            WrongCount = wrong,
            BlankCount = blank,
            NetScore = net
        });
        _db.SaveChanges();

        return new OperationResult(true, $"Deneme kaydedildi. Hesaplanan Net ({strategy.RuleDescription}): {net:F2}");
    }

    public OperationResult DeleteResult(UserSession session, int resultId)
    {
        var item = _db.ExamResults
            .Include(x => x.StudentProfile)
            .FirstOrDefault(x => x.Id == resultId);

        if (item is null)
            return new OperationResult(false, "Kayıt bulunamadı.");

        if (session.IsStudent && item.StudentProfile.UserId != session.Id)
            throw new UnauthorizedAccessException("Yalnızca kendi deneme kaydınızı silebilirsiniz.");
        if (session.IsCoach)
            throw new UnauthorizedAccessException("Koç hesapları öğrenci deneme kaydını silemez.");

        _db.ExamResults.Remove(item);
        _db.SaveChanges();
        return new OperationResult(true, "Deneme kaydı silindi.");
    }
}
