/*Implement the interface in the derived classes and test the implementation by passing some values in the Main() method.*/
using System;

public interface IPayable
{
    double CalculatePay();
}

public class HourlyEmployee : IPayable
{
    public double HoursWorked { get; set; }
    public double PayPerHour { get; set; }

    public HourlyEmployee(double hours, double rate)
    {
        HoursWorked = hours;
        PayPerHour = rate;
    }

    public double CalculatePay()
    {
        return HoursWorked * PayPerHour;
    }
}

public class PermanentEmployee : IPayable
{
    public double HRA { get; set; }
    public double DA { get; set; }
    public double Tax { get; set; }

    public PermanentEmployee(double hra, double da, double tax)
    {
        HRA = hra;
        DA = da;
        Tax = tax;
    }

    public double CalculatePay()
    {
        double total = HRA + DA;
        double netPay = total - Tax;
        return netPay;
    }
}

class Program
{
    static void Main()
    {
        IPayable emp1 = new HourlyEmployee(50, 150);
        IPayable emp2 = new PermanentEmployee(10000, 7000, 2000);

        Console.WriteLine("Hourly Employee Total Pay: " + emp1.CalculatePay());
        Console.WriteLine("Permanent Employee Net Pay: " + emp2.CalculatePay());
    }
}
