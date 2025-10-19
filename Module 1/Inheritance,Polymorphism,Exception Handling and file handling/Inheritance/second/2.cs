/*Create derived classes HourlyEmployee and PermanentEmployee from Person:

HourlyEmployee: HoursWorked, PayPerHour

PermanentEmployee: HRA, DA, Tax, NetPay, TotalPay

Create instances and test the classes.*/
using System;

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DOB { get; set; }

    public Person(string firstName, string lastName, DateTime dob)
    {
        FirstName = firstName;
        LastName = lastName;
        DOB = dob;
    }
}

public class HourlyEmployee : Person
{
    public double HoursWorked { get; set; }
    public double PayPerHour { get; set; }

    public HourlyEmployee(string fName, string lName, DateTime dob, double hours, double pay)
        : base(fName, lName, dob)
    {
        HoursWorked = hours;
        PayPerHour = pay;
    }

    public double CalculatePay() => HoursWorked * PayPerHour;
}

public class PermanentEmployee : Person
{
    public double HRA { get; set; }
    public double DA { get; set; }
    public double Tax { get; set; }
    public double NetPay { get; set; }
    public double TotalPay { get; set; }

    public PermanentEmployee(string fName, string lName, DateTime dob, double hra, double da, double tax)
        : base(fName, lName, dob)
    {
        HRA = hra;
        DA = da;
        Tax = tax;
        CalculatePay();
    }

    public void CalculatePay()
    {
        TotalPay = HRA + DA;
        NetPay = TotalPay - Tax;
    }
}

class Program
{
    static void Main()
    {
        HourlyEmployee hEmp = new HourlyEmployee("John", "Smith", new DateTime(1995, 3, 12), 40, 200);
        Console.WriteLine($"Hourly Employee Pay: {hEmp.CalculatePay()}");

        PermanentEmployee pEmp = new PermanentEmployee("Sara", "Lee", new DateTime(1988, 7, 5), 20000, 10000, 5000);
        Console.WriteLine($"Permanent Employee Net Pay: {pEmp.NetPay}");
    }
}
