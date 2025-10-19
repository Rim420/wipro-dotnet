/*Create an interface called IPayable and implement the interface in the classes HourlyEmployee and PermanentEmployee.*/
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
        return (HRA + DA) - Tax;
    }
}
