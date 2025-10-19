/*Declare a method CalculatePay in the interface and test it in the derived classes (HourlyEmployee and PermanentEmployee).*/
using System;

public interface IPayable
{
    double CalculatePay();
}

public class HourlyEmployee : IPayable
{
    public double HoursWorked { get; set; }
    public double PayPerHour { get; set; }

    public HourlyEmployee(double hoursWorked, double payPerHour)
    {
        HoursWorked = hoursWorked;
        PayPerHour = payPerHour;
    }

    public double CalculatePay()
    {
        return HoursWorked * PayPerHour;
    }
}

public class PermanentEmployee : IPayable
{
    public double BasicPay { get; set; }
    public double HRA { get; set; }
    public double Tax { get; set; }

    public PermanentEmployee(double basicPay, double hra, double tax)
    {
        BasicPay = basicPay;
        HRA = hra;
        Tax = tax;
    }

    public double CalculatePay()
    {
        return (BasicPay + HRA) - Tax;
    }
}

class Program
{
    static void Main()
    {
        HourlyEmployee emp1 = new HourlyEmployee(40, 250);
        PermanentEmployee emp2 = new PermanentEmployee(20000, 5000, 3000);

        Console.WriteLine("Hourly Employee Pay: " + emp1.CalculatePay());
        Console.WriteLine("Permanent Employee Pay: " + emp2.CalculatePay());
    }
}
