public class Department : IDepartmentService
{
    public string Name { get; set; }
    public Instructor Head { get; set; }
    public decimal Budget { get; set; }
    public DateTime BudgetStart { get; set; }
    public DateTime BudgetEnd { get; set; }
    public List<Course> Courses { get; } = new List<Course>();
}