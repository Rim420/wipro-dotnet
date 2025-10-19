/* Create another class with the name, EmployeeData having the auto implemented properties, 1. EmployeeInfo as List. Define a method that reads the employee details and stores them in a file in CSV format. To do this, the method should first read and add the employee details to the EmployeeInfo collection. Later the details present in the list should be stored in a file. Ensure that the previous data has to be retained everytime a new data is added.*/
using System;
using System.Collections.Generic;
using System.IO;

class EmployeeData
{
    public List<Employee> EmployeeInfo { get; set; }

    public EmployeeData()
    {
        EmployeeInfo = new List<Employee>();
        LoadFromFile();
    }

    public void AddEmployee(int id, string name, string designation, DateTime joiningDate, string dept)
    {
        Employee emp = new Employee
        {
            EmployeeID = id,
            EmployeeName = name,
            Designation = designation,
            JoiningDate = joiningDate,
            DepartmentName = dept
        };
        EmployeeInfo.Add(emp);
        SaveToFile();
    }

    private void LoadFromFile()
    {
        if (File.Exists("employees.csv"))
        {
            string[] lines = File.ReadAllLines("employees.csv");
            foreach (string line in lines)
            {
                string[] data = line.Split(',');
                if (data.Length == 5)
                {
                    Employee emp = new Employee
                    {
                        EmployeeID = int.Parse(data[0]),
                        EmployeeName = data[1],
                        Designation = data[2],
                        JoiningDate = DateTime.Parse(data[3]),
                        DepartmentName = data[4]
                    };
                    EmployeeInfo.Add(emp);
                }
            }
        }
    }

    private void SaveToFile()
    {
        List<string> lines = new List<string>();
        foreach (var emp in EmployeeInfo)
        {
            lines.Add($"{emp.EmployeeID},{emp.EmployeeName},{emp.Designation},{emp.JoiningDate},{emp.DepartmentName}");
        }
        File.WriteAllLines("employees.csv", lines);
    }
}

class Employee
{
    public int EmployeeID { get; set; }
    public string EmployeeName { get; set; }
    public string Designation { get; set; }
    public DateTime JoiningDate { get; set; }
    public string DepartmentName { get; set; }
}