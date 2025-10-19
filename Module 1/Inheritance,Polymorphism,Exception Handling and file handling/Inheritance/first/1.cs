/*Create a class called Person.
Populate the class with private fields:

FirstName (string)

LastName (string)

EmailAddress (string)

DateOfBirth (DateTime)

Add a constructor and read-only properties:

IsAdult – whether person is over 18

SunSign – western zodiac sign

IsBirthDay – whether today is birthday

ScreenName – default username (e.g., harijoe052580)

Then create a derived class Employee with:

Salary (double)

Finally, create objects of Employee and display computed properties.*/
using System;

public class Person
{
    private string firstName;
    private string lastName;
    private string emailAddress;
    private DateTime dateOfBirth;

    public Person(string firstName, string lastName, string email, DateTime dob)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.emailAddress = email;
        this.dateOfBirth = dob;
    }

    public bool IsAdult => (DateTime.Now.Year - dateOfBirth.Year) > 18;
    public bool IsBirthDay => dateOfBirth.Day == DateTime.Now.Day && dateOfBirth.Month == DateTime.Now.Month;

    public string SunSign
    {
        get
        {
            int month = dateOfBirth.Month;
            int day = dateOfBirth.Day;
            if ((month == 3 && day >= 21) || (month == 4 && day <= 19)) return "Aries";
            else if ((month == 4 && day >= 20) || (month == 5 && day <= 20)) return "Taurus";
            else if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) return "Gemini";
            else if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) return "Cancer";
            else if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) return "Leo";
            else if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) return "Virgo";
            else if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) return "Libra";
            else if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) return "Scorpio";
            else if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) return "Sagittarius";
            else if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) return "Capricorn";
            else if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) return "Aquarius";
            else return "Pisces";
        }
    }

    public string ScreenName => $"{firstName.ToLower()}{lastName.ToLower()}{dateOfBirth:MMddyy}";
}

public class Employee : Person
{
    public double Salary { get; set; }

    public Employee(string fName, string lName, string email, DateTime dob, double salary)
        : base(fName, lName, email, dob)
    {
        Salary = salary;
    }
}

class Program
{
    static void Main()
    {
        Employee emp = new Employee("Hari", "Doe", "hari@example.com", new DateTime(1980, 5, 25), 50000);
        Console.WriteLine($"Is Adult: {emp.IsAdult}");
        Console.WriteLine($"Sun Sign: {emp.SunSign}");
        Console.WriteLine($"Is Birthday: {emp.IsBirthDay}");
        Console.WriteLine($"Screen Name: {emp.ScreenName}");
    }
}
