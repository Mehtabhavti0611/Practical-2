using System;

namespace practical_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager m = new Manager(101, "Bhavti", 50000);
            Developer d = new Developer(102, "Priya", 60000);

            Console.WriteLine("Manager Details");
            m.Display();

            Console.WriteLine();

            Console.WriteLine("Developer Details");
            d.Display();
        }
    }
}class Employee
{
    public int EmployeeID;
    public string EmployeeName;
    public int BasicSalary;
    public Employee(int id, string name, int salary)
    {
        EmployeeID = id;
        EmployeeName = name;
        BasicSalary = salary;
    }
}
class Manager : Employee
{
    public Manager(int id, string name, int salary)
        : base(id, name, salary)
    {
    }
    public void Display()
    {
        Console.WriteLine("Employee ID: " + EmployeeID);
        Console.WriteLine("Employee Name: " + EmployeeName);
        Console.WriteLine("Basic Salary: " + BasicSalary);
    }
}
class Developer : Employee
{
    public Developer(int id, string name, int salary)
        : base(id, name, salary)
    {
    }
    public void Display()
    {
        Console.WriteLine("Employee ID: " + EmployeeID);
        Console.WriteLine("Employee Name: " + EmployeeName);
        Console.WriteLine("Basic Salary: " + BasicSalary);
    }
}