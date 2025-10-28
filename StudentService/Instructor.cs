using System;

public class Instructor : Person, IInstructorService
{
    public Department Department { get; set; }
    public DateTime JoinDate { get; set; }


    public override double CalculateSalary()
    {
        int experienceYears = DateTime.Today.Year - JoinDate.Year;
        return Salary + (Salary * 0.05 * experienceYears); 
    }

    public override void PrintDetails()
    {
        base.PrintDetails();
        Console.WriteLine($"Department: {Department.Name}, Bonus Salary: {CalculateSalary()}");
    }
    
}