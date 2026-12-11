namespace OgrenciTakip.Business.Services;

public sealed record CourseListItem(int Id, string Name, int TopicCount);

public sealed record TopicListItem(int Id, int CourseId, string CourseName, string Name)
{
    // Açılır listede "Matematik / Türev" şeklinde görünsün.
    public override string ToString() => $"{CourseName} / {Name}";
}

public interface ICatalogService
{
    IReadOnlyList<CourseListItem> GetCourses();
    IReadOnlyList<TopicListItem> GetTopics(int? courseId = null);
    OperationResult AddCourse(string name);
    OperationResult AddTopic(int courseId, string name);
}
