/*. Create an Employee Class
Question:
Create an Employee class with the following specifications:
Employee Name: string
Basic Salary, HRA, DA, TAX, Gross Pay, and Net Salary as decimal.
Calculate the HRA (15% of Basic Salary), DA (10% of Basic Salary), Gross Pay (Basic Salary + HRA + DA), Tax (8% of Gross Pay) and Net Pay (Gross Pay - Tax).
A constructor to allow you to define the Employee Name and Basic Salary.
A method CalculateNetPay to calculate the HRA, DA, Tax, Gross and Net Pay values using the criteria mentioned in Point 3.
A method Display to display the salary structure.*/
using System;

public class Employee
{
    // Properties to store employee data.
    // get; for read-only properties, private set; for calculated properties.
    public string EmployeeName { get; }
    public decimal BasicSalary { get; }
    public decimal HRA { get; private set; }
    public decimal DA { get; private set; }
    public decimal GrossPay { get; private set; }
    public decimal TAX { get; private set; }
    public decimal NetSalary { get; private set; }

    // Constructor to initialize the Employee Name and Basic Salary.
    public Employee(string employeeName, decimal basicSalary)
    {
        EmployeeName = employeeName;
        BasicSalary = basicSalary;
    }

    // Method to calculate all salary components.
    public void CalculateNetPay()
    {
        HRA = 0.15m * BasicSalary;
        DA = 0.10m * BasicSalary;
        GrossPay = BasicSalary + HRA + DA;
        TAX = 0.08m * GrossPay;
        NetSalary = GrossPay - TAX;
    }

    // Method to display the salary structure.
    public void Display()
    {
        Console.WriteLine("--- Employee Salary Structure ---");
        Console.WriteLine($"Employee Name: {EmployeeName}");
        Console.WriteLine($"Basic Salary: {BasicSalary:C}");
        Console.WriteLine($"HRA: {HRA:C}");
        Console.WriteLine($"DA: {DA:C}");
        Console.WriteLine($"Gross Pay: {GrossPay:C}");
        Console.WriteLine($"Tax: {TAX:C}");
        Console.WriteLine($"Net Salary: {NetSalary:C}");
        Console.WriteLine("---------------------------------");
    }
}
