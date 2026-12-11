using OgrenciTakip.Data;
using OgrenciTakip.Data.Entities;

namespace OgrenciTakip.Business.Services;

public class CatalogService : ICatalogService
{
    private readonly AppDbContext _db;

    public CatalogService(AppDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<CourseListItem> GetCourses()
    {
        return _db.Courses
            .OrderBy(c => c.Name)
            .Select(c => new CourseListItem(c.Id, c.Name, c.Topics.Count))
            .ToList();
    }

    public IReadOnlyList<TopicListItem> GetTopics(int? courseId = null)
    {
        var query = _db.Topics.AsQueryable();
        if (courseId.HasValue)
            query = query.Where(t => t.CourseId == courseId.Value);

        return query
            .OrderBy(t => t.Course.Name)
            .ThenBy(t => t.Name)
            .Select(t => new TopicListItem(t.Id, t.CourseId, t.Course.Name, t.Name))
            .ToList();
    }

    public OperationResult AddCourse(string name)
    {
        name = (name ?? string.Empty).Trim();
        if (name.Length == 0)
            return new OperationResult(false, "Ders adı boş olamaz.");
        if (_db.Courses.Any(c => c.Name == name))
            return new OperationResult(false, "Bu ders zaten var.");

        _db.Courses.Add(new Course { Name = name });
        _db.SaveChanges();
        return new OperationResult(true, "Ders eklendi.");
    }

    public OperationResult AddTopic(int courseId, string name)
    {
        name = (name ?? string.Empty).Trim();
        if (name.Length == 0)
            return new OperationResult(false, "Konu adı boş olamaz.");
        if (!_db.Courses.Any(c => c.Id == courseId))
            return new OperationResult(false, "Ders bulunamadı.");
        if (_db.Topics.Any(t => t.CourseId == courseId && t.Name == name))
            return new OperationResult(false, "Bu konu bu derste zaten var.");

        _db.Topics.Add(new Topic { CourseId = courseId, Name = name });
        _db.SaveChanges();
        return new OperationResult(true, "Konu eklendi.");
    }
}
