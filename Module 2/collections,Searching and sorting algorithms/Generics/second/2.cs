/* Create an Employee class with the following auto implemented properties. 1. EmployeeID as integer 2. EmployeeName as string 3. Designation as string 4. JoiningDate as DateTime 5. DepartmentName as string*/
using System;

class Employee
{
    public int EmployeeID { get; set; }
    public string EmployeeName { get; set; }
    public string Designation { get; set; }
    public DateTime JoiningDate { get; set; }
    public string DepartmentName { get; set; }
}