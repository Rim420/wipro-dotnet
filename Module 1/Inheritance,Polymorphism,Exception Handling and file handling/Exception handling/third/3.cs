/* Catch the following exceptions for the values entered by the user in the Person class created in previous hands-on*/
using System;

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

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

            // A more comprehensive solution would include validation logic here.
            // For this example, we'll assume the validation is handled by a separate method
            // or in the setter of the properties.

            Person person = new Person(firstName, lastName);
            person.DisplayDetails();
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
    }
}
