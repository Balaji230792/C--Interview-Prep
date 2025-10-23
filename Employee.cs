// See https://aka.ms/new-console-template for more information
using System.Text;

internal class Employee
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Dept { get; set; }

    public Employee(int id, string name, string dept)
    {
        Id = id;
        Name = name;
        Dept = dept;
    }

    public Employee()
    {
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Id: {Id}, Name: {Name}, Dept: {Dept}");
    }

    public virtual decimal CalculateSalary()
    {
        return 0;
    }

}

internal class FullTimeEmployee : Employee
{
    public decimal AnnualSalary { get; set; }

    public FullTimeEmployee (int id, string name, string dept, decimal snnualSalary) : base (id, name, dept)
    {
        AnnualSalary = snnualSalary;
    }

    public override decimal CalculateSalary()
    {
        return AnnualSalary / 12;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Annual Salary: {AnnualSalary}, Monthly Salary: {CalculateSalary()}");
    }
}

internal class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }
    public PartTimeEmployee(int id, string name, string dept, decimal hourlyRate, int hoursWorked) : base(id, name, dept)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }
    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Hourly Rate: {HourlyRate}, Hours Worked: {HoursWorked}, Monthly Salary: {CalculateSalary()}");
    }
}