using System;

public abstract class Person : IPersonService
{
    private string name;
    private DateTime birthDate;
    private double salary;
    private List<string> addresses = new List<string>();

    public string Name
    {
        get => name;
        set => name = value;
    }

    public DateTime BirthDate
    {
        get => birthDate;
        set => birthDate = value;
    }

    public double Salary
    {
        get => salary;
        set
        {
            if (value < 0) throw new ArgumentException("Salary cannot be negative.");
            salary = value;
        }
    }

    public List<String> Adrresses => addresses;
    public void AddAddress(string address) => addresses.Add(address);

    public int CalculateAge()
    {
        var today = DateTime.Today;
        int age = today.Year - BirthDate.Year;
        return age;
    }

    public virtual double CalculateSalary()
    {
        return Salary;
    }

    public virtual void PrintDetails()
    {
    }
}
