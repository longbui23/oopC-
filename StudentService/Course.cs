public class Course : ICourseService
{
    public string Name { get; set; }
    public List<Student> EnrolledStudents { get; } = new List<Student>();
}