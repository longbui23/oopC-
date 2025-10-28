using System;

public class Student : Person, IStudentService
{
    private Dictionary<string, string> coursesGrade = new Dictionary<string, string>();

    public void EnrollCourse(string courseName, string grade)
    {
        coursesGrade[courseName] = grade;
    }

    public double CalculateGPA()
    {
        double totalPoint = 0;
        foreach (var grade in coursesGrade.Values)
        {
            totalPoint += grade switch
            {
                "A" => 4,
                "B" => 3,
                "C" => 2,
                "D" => 1,
                "F" => 0,
                _ => 0,
            };
        }

        return totalPoint;
    }

    public override void PrintDetails()
    {
        base.PrintDetails();
        Console.WriteLine($"GPA: {CalculateGPA()}");
    }
    
}