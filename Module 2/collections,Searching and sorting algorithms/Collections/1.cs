/* Create an Employee class with the following properties:
EmployeeName as string
EmployeeID as int
Salary as double
Create another class called EmployeeDAL which has the following methods. Use an ArrayList to store the employees:
public bool AddEmployee(Employee e)
public bool DeleteEmployee(int id)
public string SearchEmployee(int id) (Returns the employee name if found, else returns null)
public Employee[] GetAllEmployeesListAll()
Write a test program to test all the functionalities.
*/
using System;
using System.Collections;

// Step 1: Create the Employee class
public class Employee
{
    public string EmployeeName { get; set; }
    public int EmployeeID { get; set; }
    public double Salary { get; set; }

    public Employee(string name, int id, double salary)
    {
        EmployeeName = name;
        EmployeeID = id;
        Salary = salary;
    }

    public override string ToString()
    {
        return $"ID: {EmployeeID}, Name: {EmployeeName}, Salary: {Salary}";
    }
}

// Step 2: Create the EmployeeDAL class
public class EmployeeDAL
{
    private ArrayList employeesList = new ArrayList();

    public bool AddEmployee(Employee e)
    {
        if (e != null)
        {
            employeesList.Add(e);
            return true;
        }
        return false;
    }

    public bool DeleteEmployee(int id)
    {
        for (int i = 0; i < employeesList.Count; i++)
        {
            if (employeesList[i] is Employee employee && employee.EmployeeID == id)
            {
                employeesList.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public string SearchEmployee(int id)
    {
        foreach (Employee employee in employeesList)
        {
            if (employee.EmployeeID == id)
            {
                return employee.EmployeeName;
            }
        }
        return null;
    }

    public Employee[] GetAllEmployeesListAll()
    {
        Employee[] employeeArray = new Employee[employeesList.Count];
        for (int i = 0; i < employeesList.Count; i++)
        {
            employeeArray[i] = (Employee)employeesList[i];
        }
        return employeeArray;
    }
}

// Step 3: Write a test program
class Program
{
    static void Main(string[] args)
    {
        EmployeeDAL dal = new EmployeeDAL();

        // Add employees
        Employee emp1 = new Employee("John Doe", 101, 50000.0);
        Employee emp2 = new Employee("Jane Smith", 102, 60000.0);
        dal.AddEmployee(emp1);
        dal.AddEmployee(emp2);

        // Display all employees
        Console.WriteLine("--- All Employees ---");
        Employee[] allEmployees = dal.GetAllEmployeesListAll();
        foreach (Employee emp in allEmployees)
        {
            Console.WriteLine(emp);
        }

        // Search for an employee
        Console.WriteLine("\n--- Searching for Employee ID 101 ---");
        string searchResult = dal.SearchEmployee(101);
        Console.WriteLine($"Employee with ID 101: {searchResult ?? "Not Found"}");

        // Delete an employee
        Console.WriteLine("\n--- Deleting Employee with ID 102 ---");
        bool deleteResult = dal.DeleteEmployee(102);
        Console.WriteLine($"Deletion successful: {deleteResult}");

        // Display all employees after deletion
        Console.WriteLine("\n--- All Employees after deletion ---");
        allEmployees = dal.GetAllEmployeesListAll();
        foreach (Employee emp in allEmployees)
        {
            Console.WriteLine(emp);
        }
    }
}

