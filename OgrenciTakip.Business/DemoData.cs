using OgrenciTakip.Business.Scoring;
using OgrenciTakip.Business.Services;
using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business;

public static class DemoData
{
    public static readonly (string Label, string Email, string Password, UserRole Role)[] Accounts =
    {
        ("Yönetici", "admin@ogrenci.local", "Admin123!", UserRole.Admin),
        ("Koç", "koc@ogrenci.local", "Coach123!", UserRole.Coach),
        ("Öğrenci", "ogrenci@ogrenci.local", "Student123!", UserRole.Student)
    };

    public static string StudentNumber { get; private set; } = string.Empty;

    public static void Seed(AppDbContext db, IAuthService auth)
    {
        if (!db.Users.Any())
        {
            foreach (var account in Accounts)
            {
                string name = "Demo " + account.Label;
                if (account.Role == UserRole.Admin) name = "Sistem Yöneticisi";
                auth.Register(name, account.Email, account.Password, account.Role);
            }
        }

        if (!db.Courses.Any())
        {
            var data = new Dictionary<string, string[]>
            {
                ["Matematik"] = new[] { "Türev", "Limit", "İntegral", "Fonksiyonlar" },
                ["Fizik"] = new[] { "Kuvvet ve Hareket", "Elektrik", "Optik" },
                ["Kimya"] = new[] { "Atom ve Periyodik Sistem", "Asitler ve Bazlar" },
                ["Türkçe"] = new[] { "Paragraf", "Dil Bilgisi" }
            };

            foreach (var (courseName, topics) in data)
            {
                var course = new Course { Name = courseName };
                foreach (string topic in topics)
                    course.Topics.Add(new Topic { Name = topic });
                db.Courses.Add(course);
            }
            db.SaveChanges();
        }

        var coach = db.Users.FirstOrDefault(u => u.Email == "koc@ogrenci.local");
        var student = db.StudentProfiles.FirstOrDefault(s => s.User.Email == "ogrenci@ogrenci.local");

        if (coach is not null && student is not null && !db.CoachStudentAssignments.Any())
        {
            db.CoachStudentAssignments.Add(new CoachStudentAssignment
            {
                CoachId = coach.Id,
                StudentProfileId = student.Id
            });
            db.SaveChanges();
        }

        if (student is not null && !db.StudyLogs.Any())
        {
            var topicIds = db.Topics.OrderBy(t => t.Id).Select(t => t.Id).Take(3).ToList();
            for (int i = 0; i < topicIds.Count; i++)
            {
                db.StudyLogs.Add(new StudyLog
                {
                    StudentProfileId = student.Id,
                    TopicId = topicIds[i],
                    StudyDate = DateTime.Today.AddDays(-(topicIds.Count - 1 - i)),
                    Minutes = 45 + 15 * i,
                    QuestionsSolved = 20 + 10 * i,
                    Note = "Örnek kayıt"
                });
            }
            db.SaveChanges();
        }

        if (student is not null && !db.ExamResults.Any())
        {
            var tyt = ExamScoringFactory.Resolve("TYT");
            db.ExamResults.AddRange(
                new ExamResult
                {
                    StudentProfileId = student.Id,
                    ExamName = "Türkiye Geneli TYT - 1",
                    ExamType = "TYT",
                    ExamDate = DateTime.Today.AddDays(-14),
                    CorrectCount = 72,
                    WrongCount = 16,
                    BlankCount = 32,
                    NetScore = tyt.CalculateNet(72, 16)
                },
                new ExamResult
                {
                    StudentProfileId = student.Id,
                    ExamName = "Türkiye Geneli TYT - 2",
                    ExamType = "TYT",
                    ExamDate = DateTime.Today.AddDays(-4),
                    CorrectCount = 81,
                    WrongCount = 12,
                    BlankCount = 27,
                    NetScore = tyt.CalculateNet(81, 12)
                });
            db.SaveChanges();
        }

        StudentNumber = student?.StudentNumber ?? string.Empty;
    }
}
