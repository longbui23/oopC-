class Program
{
    static void Main()
    {
        Student s1 = new Student { Name = "Alice", BirthDate = new DateTime(2002, 5, 1), Salary = 0 };
        s1.EnrollCourse("Math", "A");
        s1.EnrollCourse("History", "B");

        Instructor i1 = new Instructor { Name = "Dr. Smith", BirthDate = new DateTime(1980, 3, 15), Salary = 50000, JoinDate = new DateTime(2010, 9, 1) };

        Department dep = new Department { Name = "Computer Science", Head = i1, Budget = 100000, BudgetStart = DateTime.Today, BudgetEnd = DateTime.Today.AddYears(1) };
        i1.Department = dep;

        s1.PrintDetails();
        Console.WriteLine();
        i1.PrintDetails();
    }
}