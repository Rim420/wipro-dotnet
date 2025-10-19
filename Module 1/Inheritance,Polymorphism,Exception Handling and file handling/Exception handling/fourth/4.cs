/*FirstName and LastName should not be empty and only alphabets should be allowed*/
using System;
using System.Text.RegularExpressions;

public class InvalidNameException : Exception
{
    public InvalidNameException(string message) : base(message) { }
}

public class Person
{
    private string _firstName;
    private string _lastName;

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidNameException("First name cannot be empty.");
            }
            if (!Regex.IsMatch(value, "^[a-zA-Z]+$"))
            {
                throw new InvalidNameException("First name can only contain alphabets.");
            }
            _firstName = value;
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidNameException("Last name cannot be empty.");
            }
            if (!Regex.IsMatch(value, "^[a-zA-Z]+$"))
            {
                throw new InvalidNameException("Last name can only contain alphabets.");
            }
            _lastName = value;
        }
    }

    public Person(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("First Name: {0}", FirstName);
        Console.WriteLine("Last Name: {0}", LastName);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter first name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter last name: ");
            string lastName = Console.ReadLine();

            Person person = new Person(firstName, lastName);
            person.DisplayDetails();
        }
        catch (InvalidNameException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
    }
}
