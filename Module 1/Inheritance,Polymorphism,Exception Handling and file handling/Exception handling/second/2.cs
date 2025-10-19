/*In the same Program write a custom exception class called NegativeNumberException if the marks entered are less than zero*/
using System;

public class NegativeNumberException : Exception
{
    public NegativeNumberException() : base("Marks cannot be a negative number.") { }
    public NegativeNumberException(string message) : base(message) { }
}

public class Student
{
    public string Name { get; set; }
    public int Subject1Marks { get; set; }
    public int Subject2Marks { get; set; }
    public int Subject3Marks { get; set; }

    public void GetStudentDetails()
    {
        Console.Write("Enter student name: ");
        Name = Console.ReadLine();

        bool isValidInput = false;
        while (!isValidInput)
        {
            try
            {
                Console.Write("Enter marks for Subject 1: ");
                Subject1Marks = int.Parse(Console.ReadLine());
                if (Subject1Marks < 0) throw new NegativeNumberException("Subject 1 marks cannot be negative.");

                Console.Write("Enter marks for Subject 2: ");
                Subject2Marks = int.Parse(Console.ReadLine());
                if (Subject2Marks < 0) throw new NegativeNumberException("Subject 2 marks cannot be negative.");

                Console.Write("Enter marks for Subject 3: ");
                Subject3Marks = int.Parse(Console.ReadLine());
                if (Subject3Marks < 0) throw new NegativeNumberException("Subject 3 marks cannot be negative.");

                isValidInput = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter only integer values for marks.");
                isValidInput = false;
            }
            catch (NegativeNumberException ex)
            {
                Console.WriteLine(ex.Message);
                isValidInput = false;
            }
        }
    }

    public void DisplayMarksheet()
    {
        Console.WriteLine("\n--- Marksheet for {0} ---", Name);
        Console.WriteLine("Subject 1: {0}", Subject1Marks);
        Console.WriteLine("Subject 2: {0}", Subject2Marks);
        Console.WriteLine("Subject 3: {0}", Subject3Marks);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Student student = new Student();
        student.GetStudentDetails();
        student.DisplayMarksheet();
    }
}
